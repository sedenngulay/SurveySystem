using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface IAnswerTemplateRepository : IRepository<AnswerTemplate>
{
    Task<AnswerTemplate?> GetByIdWithOptionsAsync(Guid id, CancellationToken ct = default);
    Task<List<AnswerTemplate>> ListWithOptionsAsync(CancellationToken ct = default);
    Task<List<AnswerTemplate>> ListByIdsWithOptionsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task<List<AnswerTemplate>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}