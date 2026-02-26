using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface ISurveyQuestionRepository
{
    Task<SurveyQuestion?> GetAsync(Guid surveyId, Guid questionId, CancellationToken ct = default);
    Task<List<SurveyQuestion>> ListBySurveyIdAsync(Guid surveyId, CancellationToken ct = default);

    Task AddAsync(SurveyQuestion entity, CancellationToken ct = default);
    void Remove(SurveyQuestion entity);
}