using SurveySystem.Application.Contracts.Questions;
using SurveySystem.Application.Services;
using SurveySystem.API.Contracts.Questions;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;

namespace SurveySystem.Application.Services.Impl;

public sealed class AdminQuestionsService : IAdminQuestionsService
{
    private readonly IQuestionRepository _questions;
    private readonly IAnswerTemplateRepository _templates;
    private readonly IUnitOfWork _uow;

    public AdminQuestionsService(IQuestionRepository questions, IAnswerTemplateRepository templates, IUnitOfWork uow)
    {
        _questions = questions;
        _templates = templates;
        _uow = uow;
    }
    public async Task<List<QuestionItemResponse>> ListAsync(CancellationToken ct = default)
    {
        var questions = await _questions.ListAsync(ct);

        var templateIds = questions.Select(q => q.AnswerTemplateId).Distinct().ToList();
        var templates = await _templates.ListByIdsAsync(templateIds, ct);
        var templateNameMap = templates.ToDictionary(t => t.Id, t => t.Name);

        return questions.Select(q => new QuestionItemResponse
        {
            Id = q.Id,
            Text = q.Text,
            AnswerTemplate = new AnswerTemplateMiniResponse
            {
                Id = q.AnswerTemplateId,
                Name = templateNameMap.TryGetValue(q.AnswerTemplateId, out var name) ? name : ""
            }
        }).ToList();
    }

    public async Task<QuestionItemResponse?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var q = await _questions.GetByIdAsync(id, ct);
        if (q == null) return null;

        var template = await _templates.GetByIdAsync(q.AnswerTemplateId, ct);
        return new QuestionItemResponse
        {
            Id = q.Id,
            Text = q.Text,
            AnswerTemplate = new AnswerTemplateMiniResponse
            {
                Id = q.AnswerTemplateId,
                Name = template?.Name ?? ""
            }
        };
    }

    public async Task<QuestionItemResponse> CreateAsync(CreateQuestionRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
            throw new ArgumentException("Text is required.");

        var template = await _templates.GetByIdAsync(request.AnswerTemplateId, ct);
        if (template == null)
            throw new ArgumentException("AnswerTemplate not found.");

        var q = new Question(request.Text, request.AnswerTemplateId);
        await _questions.AddAsync(q, ct);
        await _uow.SaveChangesAsync(ct);

        return new QuestionItemResponse
        {
            Id = q.Id,
            Text = q.Text,
            AnswerTemplate = new AnswerTemplateMiniResponse { Id = template.Id, Name = template.Name }
        };
    }

    public async Task<QuestionItemResponse?> UpdateAsync(Guid id, CreateQuestionRequest request, CancellationToken ct = default)
    {
        var q = await _questions.GetByIdAsync(id, ct);
        if (q == null) return null;

        if (string.IsNullOrWhiteSpace(request.Text))
            throw new ArgumentException("Text is required.");

        var template = await _templates.GetByIdAsync(request.AnswerTemplateId, ct);
        if (template == null)
            throw new ArgumentException("AnswerTemplate not found.");

        q.Update(request.Text, request.AnswerTemplateId);
        await _uow.SaveChangesAsync(ct);

        return new QuestionItemResponse
        {
            Id = q.Id,
            Text = q.Text,
            AnswerTemplate = new AnswerTemplateMiniResponse { Id = template.Id, Name = template.Name }
        };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var q = await _questions.GetByIdAsync(id, ct);
        if (q == null) return false;

        _questions.Remove(q);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
