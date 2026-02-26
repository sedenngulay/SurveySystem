namespace SurveySystem.Domain.Entities;

public class AnswerOption
{
    public Guid Id { get; private set; }
    public Guid AnswerTemplateId { get; private set; }
    public string Text { get; private set; } = null!;
    public int Order { get; private set; }

    private AnswerOption() { }

    public AnswerOption(Guid templateId, string text, int order)
    {
        Id = Guid.NewGuid();
        AnswerTemplateId = templateId;

        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Option text is required.", nameof(text));
        if (order <= 0)
            throw new ArgumentException("Order must be positive.", nameof(order));

        Text = text.Trim();
        Order = order;
    }
}