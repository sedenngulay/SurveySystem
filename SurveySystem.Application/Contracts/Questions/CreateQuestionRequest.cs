namespace SurveySystem.Application.Contracts.Questions;

public record CreateQuestionRequest(string Text, Guid AnswerTemplateId);