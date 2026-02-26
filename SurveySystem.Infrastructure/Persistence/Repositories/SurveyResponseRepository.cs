using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class SurveyResponseRepository : EfRepository<SurveyResponse>, ISurveyResponseRepository
{
    public SurveyResponseRepository(SurveyDbContext db) : base(db) { }

    public Task<SurveyResponse?> GetByIdWithAnswersAsync(Guid id, CancellationToken ct = default)
        => Db.SurveyResponses.Include(x => x.Answers).FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<bool> ExistsForSurveyAndUserAsync(Guid surveyId, Guid userId, CancellationToken ct = default)
        => Db.SurveyResponses.AsNoTracking().AnyAsync(x => x.SurveyId == surveyId && x.UserId == userId, ct);

    public Task<List<SurveyResponse>> ListBySurveyIdAsync(Guid surveyId, CancellationToken ct = default)
        => Db.SurveyResponses.AsNoTracking().Where(x => x.SurveyId == surveyId).OrderByDescending(x => x.SubmittedAt).ToListAsync(ct);

    public Task<List<SurveyResponse>> ListByUserIdAsync(Guid userId, CancellationToken ct = default)
        => Db.SurveyResponses.AsNoTracking().Where(x => x.UserId == userId).OrderByDescending(x => x.SubmittedAt).ToListAsync(ct);
}
