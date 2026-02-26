using SurveySystem.Domain.Entities;

namespace SurveySystem.Domain.Aggregates;

public interface ISurveyAnswerRepository : IRepository<SurveyAnswer>
{
    Task<List<SurveyAnswer>> ListByResponseIdAsync(Guid surveyResponseId, CancellationToken ct = default);

    Task<List<(Guid QuestionId, Guid SelectedOptionId)>> ListSelectionsForSurveyAsync(Guid surveyId, CancellationToken ct = default);
}
