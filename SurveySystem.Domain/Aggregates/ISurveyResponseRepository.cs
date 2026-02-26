using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface ISurveyResponseRepository : IRepository<SurveyResponse>
{
    Task<SurveyResponse?> GetByIdWithAnswersAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsForSurveyAndUserAsync(Guid surveyId, Guid userId, CancellationToken ct = default);
    Task<List<SurveyResponse>> ListBySurveyIdAsync(Guid surveyId, CancellationToken ct = default);
    Task<List<SurveyResponse>> ListByUserIdAsync(Guid userId, CancellationToken ct = default);
}