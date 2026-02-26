namespace SurveySystem.Application.Contracts.AnswerTemplates;

public record CreateTemplateRequest(string Name, List<string> Options);