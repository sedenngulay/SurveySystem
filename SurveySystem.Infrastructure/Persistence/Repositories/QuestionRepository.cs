using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class QuestionRepository : EfRepository<Question>, IQuestionRepository
{
    public QuestionRepository(SurveyDbContext db) : base(db) { }

    public Task<List<Question>> ListByAnswerTemplateIdAsync(Guid answerTemplateId, CancellationToken ct = default)
        => Db.Questions.AsNoTracking().Where(x => x.AnswerTemplateId == answerTemplateId).ToListAsync(ct);

    public Task<List<Question>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return Task.FromResult(new List<Question>());
        return Db.Questions.AsNoTracking().Where(x => list.Contains(x.Id)).ToListAsync(ct);
    }

    public override Task<List<Question>> ListAsync(CancellationToken ct = default)
    {
        return Db.Questions.AsNoTracking().ToListAsync(ct);
    }
}
