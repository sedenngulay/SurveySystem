using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface ISurveyRepository : IRepository<Survey>
{
    Task<Survey?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default);
    Task<List<Survey>> ListAssignedActiveForUserAsync(Guid userId, DateTime utcNow, CancellationToken ct = default);
}