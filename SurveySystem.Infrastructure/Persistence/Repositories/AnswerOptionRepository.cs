using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class AnswerOptionRepository : EfRepository<AnswerOption>, IAnswerOptionRepository
{
    public AnswerOptionRepository(SurveyDbContext db) : base(db) { }

    public Task<List<AnswerOption>> ListByTemplateIdAsync(Guid answerTemplateId, CancellationToken ct = default)
        => Db.AnswerOptions.AsNoTracking()
            .Where(x => x.AnswerTemplateId == answerTemplateId)
            .OrderBy(x => x.Order)
            .ToListAsync(ct);

    public Task<List<AnswerOption>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return Task.FromResult(new List<AnswerOption>());
        return Db.AnswerOptions.AsNoTracking().Where(x => list.Contains(x.Id)).ToListAsync(ct);
    }
}
