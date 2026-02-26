namespace SurveySystem.Domain.Entities;

public class AnswerTemplate
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public IReadOnlyCollection<AnswerOption> Options => _options.AsReadOnly();
    private readonly List<AnswerOption> _options = new();

    private AnswerTemplate() { }

    public AnswerTemplate(string name, IEnumerable<string> optionTexts)
    {
        Id = Guid.NewGuid();
        Update(name, optionTexts);
    }

    public void Update(string name, IEnumerable<string> optionTexts)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Template name is required.", nameof(name));

        var list = optionTexts?
            .Select(x => x?.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList() ?? throw new ArgumentException("Options are required.", nameof(optionTexts));

        if (list.Count < 2 || list.Count > 4)
            throw new InvalidOperationException("Option count must be between 2 and 4.");

        Name = name.Trim();

        _options.Clear();
        for (int i = 0; i < list.Count; i++)
            _options.Add(new AnswerOption(Id, list[i]!, i + 1));
    }
}