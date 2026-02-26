namespace SurveySystem.Domain.Entities;

public class SurveyQuestion
{
    public Guid SurveyId { get; private set; }
    public Guid QuestionId { get; private set; }
    public int Order { get; private set; }

    private SurveyQuestion() { }

    public SurveyQuestion(Guid surveyId, Guid questionId, int order)
    {
        SurveyId = surveyId;
        QuestionId = questionId;
        Order = order;
    }
}