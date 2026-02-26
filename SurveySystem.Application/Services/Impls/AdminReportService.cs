using SurveySystem.Application.Contracts.Reports;
using SurveySystem.Application.Services;
using SurveySystem.Domain.Aggregates;

namespace SurveySystem.Application.Services.Impl;

public sealed class AdminReportsService : IAdminReportsService
{
    private readonly ISurveyRepository _surveys;
    private readonly ISurveyAssignmentRepository _assignments;
    private readonly ISurveyResponseRepository _responses;
    private readonly ISurveyAnswerRepository _answers;
    private readonly IQuestionRepository _questions;
    private readonly IAnswerTemplateRepository _templates;
    private readonly IUserRepository _users;

    public AdminReportsService(
        ISurveyRepository surveys,
        ISurveyAssignmentRepository assignments,
        ISurveyResponseRepository responses,
        ISurveyAnswerRepository answers,
        IQuestionRepository questions,
        IAnswerTemplateRepository templates,
        IUserRepository users)
    {
        _surveys = surveys;
        _assignments = assignments;
        _responses = responses;
        _answers = answers;
        _questions = questions;
        _templates = templates;
        _users = users;
    }

    public async Task<ReportCompletionResponse?> GetCompletionAsync(Guid surveyId, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdAsync(surveyId, ct);
        if (survey == null) return null;

        var assigned = await _assignments.ListBySurveyIdAsync(surveyId, ct);
        var assignedUserIds = assigned.Select(a => a.UserId).Distinct().ToList();

        if (assignedUserIds.Count == 0)
        {
            return new ReportCompletionResponse
            {
                SurveyId = surveyId,
                AssignedCount = 0,
                CompletedCount = 0,
                NotCompletedCount = 0,
                Completed = new List<CompletedUserItem>(),
                NotCompleted = new List<NotCompletedUserItem>()
            };
        }

        var responses = await _responses.ListBySurveyIdAsync(surveyId, ct);
        var responseMap = responses.ToDictionary(r => r.UserId, r => r.SubmittedAt);

        var users = await _users.ListByIdsAsync(assignedUserIds, ct);

        var completed = users
            .Where(u => responseMap.ContainsKey(u.Id))
            .Select(u => new CompletedUserItem
            {
                Id = u.Id,
                Email = u.Email,
                SubmittedAt = responseMap[u.Id]
            })
            .OrderBy(x => x.Email)
            .ToList();

        var notCompleted = users
            .Where(u => !responseMap.ContainsKey(u.Id))
            .Select(u => new NotCompletedUserItem
            {
                Id = u.Id,
                Email = u.Email
            })
            .OrderBy(x => x.Email)
            .ToList();

        return new ReportCompletionResponse
        {
            SurveyId = surveyId,
            AssignedCount = assignedUserIds.Count,
            CompletedCount = completed.Count,
            NotCompletedCount = notCompleted.Count,
            Completed = completed,
            NotCompleted = notCompleted
        };
    }

    public async Task<ReportDistributionResponse?> GetDistributionAsync(Guid surveyId, CancellationToken ct = default)
    {
        var survey = await _surveys.GetByIdWithDetailsAsync(surveyId, ct);
        if (survey == null) return null;

        var orderedQuestionIds = survey.Questions.OrderBy(x => x.Order).Select(x => x.QuestionId).ToList();
        if (orderedQuestionIds.Count == 0)
        {
            return new ReportDistributionResponse
            {
                SurveyId = surveyId,
                TotalResponses = 0,
                Questions = new List<SurveyDistributionQuestionItem>()
            };
        }

        var questions = await _questions.ListByIdsAsync(orderedQuestionIds, ct);
        var qMap = questions.ToDictionary(q => q.Id);

        var templateIds = questions.Select(q => q.AnswerTemplateId).Distinct().ToList();
        var templates = await _templates.ListByIdsWithOptionsAsync(templateIds, ct);
        var tMap = templates.ToDictionary(t => t.Id);

        var selections = await _answers.ListSelectionsForSurveyAsync(surveyId, ct);

        var answerCount = selections
            .GroupBy(x => (x.QuestionId, x.SelectedOptionId))
            .ToDictionary(g => g.Key, g => g.Count());

        var questionItems = orderedQuestionIds.Select(qid =>
        {
            var q = qMap[qid];
            var t = tMap[q.AnswerTemplateId];

            var opts = t.Options
                .OrderBy(o => o.Order)
                .Select(o => new SurveyDistributionOptionItem
                {
                    Id = o.Id,
                    Text = o.Text,
                    Order = o.Order,
                    Count = answerCount.TryGetValue((qid, o.Id), out var c) ? c : 0
                })
                .ToList();

            return new SurveyDistributionQuestionItem
            {
                QuestionId = q.Id,
                QuestionText = q.Text,
                Options = opts
            };
        }).ToList();

        var totalResponses = (await _responses.ListBySurveyIdAsync(surveyId, ct)).Count;

        return new ReportDistributionResponse
        {
            SurveyId = surveyId,
            TotalResponses = totalResponses,
            Questions = questionItems
        };
    }
}
