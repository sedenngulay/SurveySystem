using Microsoft.EntityFrameworkCore;
using SurveySystem.Application.Contracts.Surveys;
using SurveySystem.Application.Services;
using SurveySystem.Domain.Aggregates;

namespace SurveySystem.Application.Services.Impl;

public sealed class MeSurveysService : IMeSurveysService
{
    private readonly ISurveyRepository _surveys;
    private readonly ISurveyAssignmentRepository _assignments;
    private readonly ISurveyResponseRepository _responses;
    private readonly ISurveyAnswerRepository _answers;
    private readonly IQuestionRepository _questions;
    private readonly IAnswerOptionRepository _options;
    private readonly IAnswerTemplateRepository _templates;
    private readonly IUserRepository _users;
    private readonly IUnitOfWork _uow;

    public MeSurveysService(
        ISurveyRepository surveys,
        ISurveyAssignmentRepository assignments,
        ISurveyResponseRepository responses,
        ISurveyAnswerRepository answers,
        IQuestionRepository questions,
        IAnswerOptionRepository options,
        IAnswerTemplateRepository templates,
        IUserRepository users,
        IUnitOfWork uow)
    {
        _surveys = surveys;
        _assignments = assignments;
        _responses = responses;
        _answers = answers;
        _questions = questions;
        _options = options;
        _templates = templates;
        _users = users;
        _uow = uow;
    }

    public async Task<List<AssignedSurveyResponse>> ListAssignedActiveAsync(Guid userId, DateTime utcNow, CancellationToken ct = default)
    {
        var surveys = await _surveys.ListAssignedActiveForUserAsync(userId, utcNow, ct);
        if (surveys.Count == 0) return new List<AssignedSurveyResponse>();

        var result = new List<AssignedSurveyResponse>();
        foreach (var s in surveys)
        {
            var already = await _responses.ExistsForSurveyAndUserAsync(s.Id, userId, ct);
            if (already) continue;

            result.Add(new AssignedSurveyResponse
            {
                Id = s.Id,
                Title = s.Title,
                StartDate = s.StartDate,
                EndDate = s.EndDate
            });
        }
        return result;
    }

    public async Task<SurveyDetailResponse?> GetDetailAsync(Guid userId, Guid surveyId, DateTime utcNow, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdWithDetailsAsync(surveyId, ct);
        if (survey == null) return null;

        if (!survey.IsActive || survey.StartDate > utcNow || survey.EndDate < utcNow)
            throw new ArgumentException("Survey is not active or not in date range.");

        var assigned = await _assignments.GetAsync(surveyId, userId, ct);
        if (assigned == null)
            throw new InvalidOperationException("Not assigned.");

        var already = await _responses.ExistsForSurveyAndUserAsync(surveyId, userId, ct);
        if (already)
            throw new ArgumentException("Survey already submitted.");

        return await BuildDetailAsync(survey, ct);
    }

    public async Task<SubmitSurveyResponse?> SubmitAsync(Guid userId, Guid surveyId, SubmitSurveyRequest request, DateTime utcNow, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdWithDetailsAsync(surveyId, ct);
        if (survey == null) return null;

        if (!survey.IsActive || survey.StartDate > utcNow || survey.EndDate < utcNow)
            throw new ArgumentException("Survey is not active or not in date range.");

        var assigned = await _assignments.GetAsync(surveyId, userId, ct);
        if (assigned == null)
            throw new InvalidOperationException("Not assigned.");

        var already = await _responses.ExistsForSurveyAndUserAsync(surveyId, userId, ct);
        if (already)
            throw new ArgumentException("Survey already submitted.");

        var orderedQuestionIds = survey.Questions.OrderBy(x => x.Order).Select(x => x.QuestionId).ToList();
        var questionIdSet = orderedQuestionIds.ToHashSet();

        var answers = request.Answers ?? new List<SubmitAnswerDto>();

        if (answers.Count != questionIdSet.Count)
            throw new ArgumentException("Answer count must match question count.");

        if (answers.Select(a => a.QuestionId).Distinct().Count() != answers.Count)
            throw new ArgumentException("Duplicate QuestionId in answers.");

        if (answers.Any(a => !questionIdSet.Contains(a.QuestionId)))
            throw new ArgumentException("One or more QuestionIds are invalid for this survey.");

        var questions = await _questions.ListByIdsAsync(orderedQuestionIds, ct);
        var qTemplateMap = questions.ToDictionary(q => q.Id, q => q.AnswerTemplateId);

        var optionIds = answers.Select(a => a.SelectedOptionId).Distinct().ToList();
        var options = await _options.ListByIdsAsync(optionIds, ct);
        if (options.Count != optionIds.Distinct().Count())
            throw new ArgumentException("One or more SelectedOptionIds are invalid.");

        var optTemplateMap = options.ToDictionary(o => o.Id, o => o.AnswerTemplateId);

        foreach (var a in answers)
        {
            var templateId = qTemplateMap[a.QuestionId];
            if (!optTemplateMap.TryGetValue(a.SelectedOptionId, out var optTemplateId) || optTemplateId != templateId)
                throw new ArgumentException("Selected option does not belong to question template.");
        }

        var response = new SurveySystem.Domain.Entities.SurveyResponse(surveyId, userId);
        await _responses.AddAsync(response, ct);

        foreach (var a in answers)
            await _answers.AddAsync(new SurveySystem.Domain.Entities.SurveyAnswer(response.Id, a.QuestionId, a.SelectedOptionId), ct);

        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new ArgumentException("Survey already submitted.");
        }

        return new SubmitSurveyResponse
        {
            SurveyId = surveyId,
            ResponseId = response.Id,
            SubmittedAt = response.SubmittedAt
        };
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
