namespace SurveySystem.Application.Contracts.Surveys;

public record SubmitSurveyRequest(List<SubmitAnswerDto> Answers);
public record SubmitAnswerDto(Guid QuestionId, Guid SelectedOptionId);