using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class SurveyAnswerRepository : EfRepository<SurveyAnswer>, ISurveyAnswerRepository
{
    public SurveyAnswerRepository(SurveyDbContext db) : base(db) { }

    public Task<List<SurveyAnswer>> ListByResponseIdAsync(Guid surveyResponseId, CancellationToken ct = default)
        => Db.SurveyAnswers.AsNoTracking().Where(x => x.SurveyResponseId == surveyResponseId).ToListAsync(ct);

    public Task<List<(Guid QuestionId, Guid SelectedOptionId)>> ListSelectionsForSurveyAsync(Guid surveyId, CancellationToken ct = default)
        => Db.SurveyAnswers.AsNoTracking()
            .Join(Db.SurveyResponses.AsNoTracking().Where(r => r.SurveyId == surveyId),
                a => a.SurveyResponseId,
                r => r.Id,
                (a, r) => new { a.QuestionId, a.SelectedOptionId })
            .Select(x => new ValueTuple<Guid, Guid>(x.QuestionId, x.SelectedOptionId))
            .ToListAsync(ct);
}
