using SurveySystem.Application.Contracts.Surveys;
using SurveySystem.Application.Services;
using SurveySystem.Domain.Aggregates;

namespace SurveySystem.Application.Services.Impl;

public sealed class AdminSurveysService : IAdminSurveysService
{
    private readonly ISurveyRepository _surveys;
    private readonly IQuestionRepository _questions;
    private readonly IAnswerTemplateRepository _templates;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public AdminSurveysService(
        ISurveyRepository surveys,
        IQuestionRepository questions,
        IAnswerTemplateRepository templates,
        IUserRepository users,
        IUnitOfWork uow)
    {
        _surveys = surveys;
        _questions = questions;
        _templates = templates;
        _users = users;
        _uow = uow;
    }

    public async Task<List<SurveyDetailResponse>> ListAsync(CancellationToken ct = default)
    {
        var items = await _surveys.ListAsync(ct);

        return items.Select(s => new SurveyDetailResponse
        {
            Id = s.Id,
            Title = s.Title,
            Description = s.Description,
            StartDate = s.StartDate,
            EndDate = s.EndDate,
            IsActive = s.IsActive,
            AssignedUserCount = s.Assignments.Count,
            QuestionCount = s.Questions.Count,
            Questions = Array.Empty<SurveyDetailQuestionResponse>(),
            AssignedUsers = Array.Empty<SurveyAssignedUserResponse>()
        }).ToList();
    }

    public async Task<SurveyDetailResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdWithDetailsAsync(id, ct);
        if (survey == null) return null;

        return await BuildDetailAsync(survey, ct);
    }

    public async Task<SurveyDetailResponse> CreateAsync(CreateSurveyRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.");

        if (request.EndDate < request.StartDate)
            throw new ArgumentException("EndDate cannot be earlier than StartDate.");

        var qIds = request.QuestionIdsInOrder?.Where(x => x != Guid.Empty).Distinct().ToList() ?? new();
        if (qIds.Count == 0)
            throw new ArgumentException("At least one question is required.");

        var uIds = request.AssignedUserIds?.Where(x => x != Guid.Empty).Distinct().ToList() ?? new();

        var existingQuestions = await _questions.ListByIdsAsync(qIds, ct);
        var qSet = existingQuestions.Select(x => x.Id).ToHashSet();
        if (qIds.Any(id => !qSet.Contains(id)))
            throw new ArgumentException("One or more QuestionIds are invalid.");

        if (uIds.Count > 0)
        {
            var existingUsers = await _users.ListByIdsAsync(uIds, ct);
            var uSet = existingUsers.Select(x => x.Id).ToHashSet();
            if (uIds.Any(id => !uSet.Contains(id)))
                throw new ArgumentException("One or more AssignedUserIds are invalid.");
        }

        var survey = new SurveySystem.Domain.Entities.Survey(
            request.Title,
            request.Description,
            request.StartDate,
            request.EndDate,
            request.IsActive);

        survey.SetQuestions(qIds);
        survey.SetAssignments(uIds);

        await _surveys.AddAsync(survey, ct);
        await _uow.SaveChangesAsync(ct);

        // reload details
        var loaded = await _surveys.GetByIdWithDetailsAsync(survey.Id, ct) ?? survey;
        return await BuildDetailAsync(loaded, ct);
    }

    public async Task<SurveyDetailResponse?> UpdateAsync(Guid id, CreateSurveyRequest request, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdWithDetailsAsync(id, ct);
        if (survey == null) return null;

        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required.");

        if (request.EndDate < request.StartDate)
            throw new ArgumentException("EndDate cannot be earlier than StartDate.");

        var qIds = request.QuestionIdsInOrder?.Where(x => x != Guid.Empty).Distinct().ToList() ?? new();
        if (qIds.Count == 0)
            throw new ArgumentException("At least one question is required.");

        var uIds = request.AssignedUserIds?.Where(x => x != Guid.Empty).Distinct().ToList() ?? new();

        survey.UpdateInfo(request.Title, request.Description, request.StartDate, request.EndDate, request.IsActive);
        survey.SetQuestions(qIds);
        survey.SetAssignments(uIds);

        await _uow.SaveChangesAsync(ct);

        var loaded = await _surveys.GetByIdWithDetailsAsync(survey.Id, ct) ?? survey;
        return await BuildDetailAsync(loaded, ct);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdAsync(id, ct);
        if (survey == null) return false;

        _surveys.Remove(survey);
        await _uow.SaveChangesAsync(ct);
        return true;
    }

    private async Task<SurveyDetailResponse> BuildDetailAsync(SurveySystem.Domain.Entities.Survey survey, CancellationToken ct)
    {
        var orderedQuestionIds = survey.Questions.OrderBy(x => x.Order).Select(x => x.QuestionId).ToList();
        var questions = await _questions.ListByIdsAsync(orderedQuestionIds, ct);
        var qMap = questions.ToDictionary(x => x.Id);

        var templateIds = questions.Select(x => x.AnswerTemplateId).Distinct().ToList();
        var templates = await _templates.ListByIdsWithOptionsAsync(templateIds, ct);
        var tMap = templates.ToDictionary(x => x.Id);

        var questionResponses = orderedQuestionIds.Select(qid =>
        {
            var q = qMap[qid];
            var t = tMap[q.AnswerTemplateId];

            return new SurveyDetailQuestionResponse
            {
                Id = q.Id,
                Text = q.Text,
                Options = t.Options.OrderBy(o => o.Order).Select(o => new SurveyDetailOptionResponse
                {
                    Id = o.Id,
                    Text = o.Text,
                    Order = o.Order
                }).ToList()
            };
        }).ToList();

        var assignedUserIds = survey.Assignments.Select(a => a.UserId).Distinct().ToList();
        var users = await _users.ListByIdsAsync(assignedUserIds, ct);

        return new SurveyDetailResponse
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            StartDate = survey.StartDate,
            EndDate = survey.EndDate,
            IsActive = survey.IsActive,
            AssignedUserCount = assignedUserIds.Count,
            QuestionCount = orderedQuestionIds.Count,
            Questions = questionResponses,
            AssignedUsers = users.OrderBy(u => u.Email).Select(u => new SurveyAssignedUserResponse
            {
                Id = u.Id,
                Email = u.Email
            }).ToList()
        };
    }
}
