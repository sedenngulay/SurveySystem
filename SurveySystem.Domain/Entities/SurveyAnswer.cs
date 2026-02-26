namespace SurveySystem.Domain.Entities;

public class SurveyAnswer
{
    public Guid Id { get; private set; }
    public Guid SurveyResponseId { get; private set; }
    public Guid QuestionId { get; private set; }
    public Guid SelectedOptionId { get; private set; }

    private SurveyAnswer() { }

    public SurveyAnswer(Guid responseId, Guid questionId, Guid selectedOptionId)
    {
        Id = Guid.NewGuid();
        SurveyResponseId = responseId;
        QuestionId = questionId;
        SelectedOptionId = selectedOptionId;
    }
}