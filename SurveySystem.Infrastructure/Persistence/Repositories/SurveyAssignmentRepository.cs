using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class SurveyAssignmentRepository : ISurveyAssignmentRepository
{
    private readonly SurveyDbContext _db;
    public SurveyAssignmentRepository(SurveyDbContext db) => _db = db;

    public Task<SurveyAssignment?> GetAsync(Guid surveyId, Guid userId, CancellationToken ct = default)
        => _db.SurveyAssignments.FirstOrDefaultAsync(x => x.SurveyId == surveyId && x.UserId == userId, ct);

    public Task<List<SurveyAssignment>> ListBySurveyIdAsync(Guid surveyId, CancellationToken ct = default)
        => _db.SurveyAssignments.AsNoTracking()
            .Where(x => x.SurveyId == surveyId)
            .OrderByDescending(x => x.AssignedAt)
            .ToListAsync(ct);

    public Task<List<SurveyAssignment>> ListByUserIdAsync(Guid userId, CancellationToken ct = default)
        => _db.SurveyAssignments.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.AssignedAt)
            .ToListAsync(ct);

    public Task AddAsync(SurveyAssignment entity, CancellationToken ct = default)
        => _db.SurveyAssignments.AddAsync(entity, ct).AsTask();

    public void Remove(SurveyAssignment entity) => _db.SurveyAssignments.Remove(entity);
}
