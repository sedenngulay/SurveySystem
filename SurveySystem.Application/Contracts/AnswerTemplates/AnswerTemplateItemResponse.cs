public class AnswerTemplateItemResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = null!;
    public List<string> Options { get; init; } = new();
}