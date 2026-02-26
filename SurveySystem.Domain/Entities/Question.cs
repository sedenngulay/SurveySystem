namespace SurveySystem.Domain.Entities;

public class Question
{
    public Guid Id { get; private set; }
    public string Text { get; private set; } = null!;
    public Guid AnswerTemplateId { get; private set; }
    public AnswerTemplate AnswerTemplate { get; private set; } = null!;

    private Question() { }

    public Question(string text, Guid answerTemplateId)
    {
        Id = Guid.NewGuid();
        Update(text, answerTemplateId);
    }

    public void Update(string text, Guid answerTemplateId)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Question text is required.", nameof(text));
        if (answerTemplateId == Guid.Empty)
            throw new ArgumentException("AnswerTemplateId is required.", nameof(answerTemplateId));

        Text = text.Trim();
        AnswerTemplateId = answerTemplateId;
    }
}