using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface IAnswerOptionRepository : IRepository<AnswerOption>
{
    Task<List<AnswerOption>> ListByTemplateIdAsync(Guid answerTemplateId, CancellationToken ct = default);
    Task<List<AnswerOption>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}