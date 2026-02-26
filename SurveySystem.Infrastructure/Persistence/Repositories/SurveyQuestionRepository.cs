using Microsoft.EntityFrameworkCore;
using SurveySystem.Domain.Aggregates;
using SurveySystem.Domain.Entities;
using SurveySystem.Infrastructure.Persistence;

namespace SurveySystem.Infrastructure.Persistence.Repositories;

public sealed class SurveyQuestionRepository : ISurveyQuestionRepository
{
    private readonly SurveyDbContext _db;
    public SurveyQuestionRepository(SurveyDbContext db) => _db = db;

    public Task<SurveyQuestion?> GetAsync(Guid surveyId, Guid questionId, CancellationToken ct = default)
        => _db.SurveyQuestions.FirstOrDefaultAsync(x => x.SurveyId == surveyId && x.QuestionId == questionId, ct);

    public Task<List<SurveyQuestion>> ListBySurveyIdAsync(Guid surveyId, CancellationToken ct = default)
        => _db.SurveyQuestions.AsNoTracking()
            .Where(x => x.SurveyId == surveyId)
            .OrderBy(x => x.Order)
            .ToListAsync(ct);

    public Task AddAsync(SurveyQuestion entity, CancellationToken ct = default)
        => _db.SurveyQuestions.AddAsync(entity, ct).AsTask();

    public void Remove(SurveyQuestion entity) => _db.SurveyQuestions.Remove(entity);
}
