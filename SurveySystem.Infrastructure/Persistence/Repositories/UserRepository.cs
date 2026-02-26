using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class UserRepository : EfRepository<User>, IUserRepository
{
    public UserRepository(SurveyDbContext db) : base(db) { }

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Db.Users.FirstOrDefaultAsync(x => x.Email == email, ct);

    public Task<List<User>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return Task.FromResult(new List<User>());
        return Db.Users.AsNoTracking().Where(x => list.Contains(x.Id)).ToListAsync(ct);
    }
}
