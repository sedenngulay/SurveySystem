using SurveySystem.Application.Contracts.Questions;
using SurveySystem.API.Contracts.Questions;

namespace SurveySystem.Application.Services;

public interface IAdminQuestionsService
{
    Task<List<QuestionItemResponse>> ListAsync(CancellationToken ct = default);
    Task<QuestionItemResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<QuestionItemResponse> CreateAsync(CreateQuestionRequest request, CancellationToken ct = default);
    Task<QuestionItemResponse?> UpdateAsync(Guid id, CreateQuestionRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
