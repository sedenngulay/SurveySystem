using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface ISurveyAssignmentRepository
{
    Task<SurveyAssignment?> GetAsync(Guid surveyId, Guid userId, CancellationToken ct = default);
    Task<List<SurveyAssignment>> ListBySurveyIdAsync(Guid surveyId, CancellationToken ct = default);
    Task<List<SurveyAssignment>> ListByUserIdAsync(Guid userId, CancellationToken ct = default);

    Task AddAsync(SurveyAssignment entity, CancellationToken ct = default);
    void Remove(SurveyAssignment entity);
}