using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface IQuestionRepository : IRepository<Question>
{
    Task<List<Question>> ListByAnswerTemplateIdAsync(Guid answerTemplateId, CancellationToken ct = default);
    Task<List<Question>> ListByIdsAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
}