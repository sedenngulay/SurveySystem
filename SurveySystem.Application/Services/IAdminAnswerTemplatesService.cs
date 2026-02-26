using SurveySystem.Application.Contracts.AnswerTemplates;

namespace SurveySystem.Application.Services;

public interface IAdminAnswerTemplatesService
{
    Task<List<AnswerTemplateItemResponse>> ListAsync(CancellationToken ct = default);
    Task<AnswerTemplateItemResponse> CreateAsync(CreateTemplateRequest request, CancellationToken ct = default);
    Task<AnswerTemplateItemResponse?> UpdateAsync(Guid id, CreateTemplateRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
