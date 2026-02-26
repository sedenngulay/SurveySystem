using SurveySystem.Application.Contracts.Surveys;

namespace SurveySystem.Application.Services;

public interface IAdminSurveysService
{
    Task<List<SurveyDetailResponse>> ListAsync(CancellationToken ct = default);
    Task<SurveyDetailResponse?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<SurveyDetailResponse> CreateAsync(CreateSurveyRequest request, CancellationToken ct = default);
    Task<SurveyDetailResponse?> UpdateAsync(Guid id, CreateSurveyRequest request, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}
