using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class AnswerTemplateRepository : EfRepository<AnswerTemplate>, IAnswerTemplateRepository
{
    public AnswerTemplateRepository(SurveyDbContext db) : base(db) { }

    public Task<AnswerTemplate?> GetByIdWithOptionsAsync(Guid id, CancellationToken ct = default)
        => Db.AnswerTemplates.Include(x => x.Options).FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<List<AnswerTemplate>> ListWithOptionsAsync(CancellationToken ct = default)
        => Db.AnswerTemplates.AsNoTracking().Include(x => x.Options).ToListAsync(ct);

    public Task<List<AnswerTemplate>> ListByIdsWithOptionsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return Task.FromResult(new List<AnswerTemplate>());
        return Db.AnswerTemplates.AsNoTracking()
            .Include(x => x.Options)
            .Where(x => list.Contains(x.Id))
            .ToListAsync(ct);
    }

    public Task<List<AnswerTemplate>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        return Db.AnswerTemplates.AsNoTracking()
            .Where(t => list.Contains(t.Id))
            .ToListAsync(ct);
    }
}
