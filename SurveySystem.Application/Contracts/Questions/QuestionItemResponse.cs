namespace SurveySystem.API.Contracts.Questions;

public class QuestionItemResponse
{
    public Guid Id { get; init; }
    public string Text { get; init; } = null!;
    public AnswerTemplateMiniResponse AnswerTemplate { get; init; } = null!;
}

public class AnswerTemplateMiniResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
}