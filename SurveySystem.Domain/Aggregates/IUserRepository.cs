using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<List<User>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}