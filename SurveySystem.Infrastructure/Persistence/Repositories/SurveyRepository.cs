using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class SurveyRepository : EfRepository<Survey>, ISurveyRepository
{
    public SurveyRepository(SurveyDbContext db) : base(db) { }

    public Task<Survey?> GetByIdWithDetailsAsync(Guid id, CancellationToken ct = default)
        => Db.Surveys
            .Include(x => x.Questions)
            .Include(x => x.Assignments)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<Survey>> ListAssignedActiveForUserAsync(Guid userId, DateTime utcNow, CancellationToken ct = default)
        => Db.Surveys.AsNoTracking()
            .Where(s => s.IsActive && s.StartDate <= utcNow && s.EndDate >= utcNow)
            .Where(s => s.Assignments.Any(a => a.UserId == userId))
            .ToListAsync(ct);
}
