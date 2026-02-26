using SurveySystem.Application.Contracts.Surveys;

namespace SurveySystem.Application.Services;

public interface IMeSurveysService
{
    Task<List<AssignedSurveyResponse>> ListAssignedActiveAsync(Guid userId, DateTime utcNow, CancellationToken ct = default);
    Task<SurveyDetailResponse?> GetDetailAsync(Guid userId, Guid surveyId, DateTime utcNow, CancellationToken ct = default);
    Task<SubmitSurveyResponse?> SubmitAsync(Guid userId, Guid surveyId, SubmitSurveyRequest request, DateTime utcNow, CancellationToken ct = default);
}
