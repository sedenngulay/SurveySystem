using SurveySystem.Application.Contracts.AnswerTemplates;
using SurveySystem.Application.Services;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;

namespace SurveySystem.Application.Services.Impl;

public sealed class AdminAnswerTemplatesService : IAdminAnswerTemplatesService
{
    private readonly IAnswerTemplateRepository _templates;
    private readonly IUnitOfWork _uow;

    public AdminAnswerTemplatesService(IAnswerTemplateRepository templates, IUnitOfWork uow)
    {
        _templates = templates;
        _uow = uow;
    }

    public async Task<List<AnswerTemplateItemResponse>> ListAsync(CancellationToken ct = default)
    {
        var items = await _templates.ListWithOptionsAsync(ct);
        return items.Select(t => new AnswerTemplateItemResponse
        {
            Id = t.Id,
            Name = t.Name,
            Options = t.Options.OrderBy(o => o.Order).Select(o => o.Text).ToList()
        }).ToList();
    }

    public async Task<AnswerTemplateItemResponse> CreateAsync(CreateTemplateRequest request, CancellationToken ct = default)
    {
        var template = new AnswerTemplate(request.Name, request.Options);

        await _templates.AddAsync(template, ct);
        await _uow.SaveChangesAsync(ct);

        return new AnswerTemplateItemResponse
        {
            Id = template.Id,
            Name = template.Name,
            Options = template.Options.OrderBy(o => o.Order).Select(o => o.Text).ToList()
        };
    }

    public async Task<AnswerTemplateItemResponse?> UpdateAsync(Guid id, CreateTemplateRequest request, CancellationToken ct = default)
    {
        var template = await _templates.GetByIdWithOptionsAsync(id, ct);
        if (template == null) return null;

        template.Update(request.Name, request.Options);
        await _uow.SaveChangesAsync(ct);

        return new AnswerTemplateItemResponse
        {
            Id = template.Id,
            Name = template.Name,
            Options = template.Options.OrderBy(o => o.Order).Select(o => o.Text).ToList()
        };
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var template = await _templates.GetByIdAsync(id, ct);
        if (template == null) return false;

        _templates.Remove(template);
        await _uow.SaveChangesAsync(ct);
        return true;
    }
}
