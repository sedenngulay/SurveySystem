namespace SurveySystem.Domain.Entities;

public class Survey
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsActive { get; private set; }

    public ICollection<SurveyQuestion> Questions { get; private set; } = new List<SurveyQuestion>();
    public ICollection<SurveyAssignment> Assignments { get; private set; } = new List<SurveyAssignment>();

    private Survey() { }

    public Survey(string title, string? description, DateTime startDate, DateTime endDate, bool isActive)
    {
        Id = Guid.NewGuid();
        UpdateInfo(title, description, startDate, endDate, isActive);
    }

    public void UpdateInfo(string title, string? description, DateTime startDate, DateTime endDate, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title is required.", nameof(title));

        if (endDate < startDate)
            throw new InvalidOperationException("EndDate cannot be earlier than StartDate.");

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        StartDate = startDate;
        EndDate = endDate;
        IsActive = isActive;
    }

    public void SetQuestions(IEnumerable<Guid> questionIdsInOrder)
    {
        var ids = questionIdsInOrder?.Where(x => x != Guid.Empty).Distinct().ToList()
                  ?? throw new ArgumentException("Questions are required.");

        if (ids.Count == 0)
            throw new InvalidOperationException("At least one question is required.");

        Questions.Clear();
        for (int i = 0; i < ids.Count; i++)
            Questions.Add(new SurveyQuestion(Id, ids[i], i + 1));
    }

    public void SetAssignments(IEnumerable<Guid> userIds)
    {
        var ids = userIds?.Where(x => x != Guid.Empty).Distinct().ToList()
                  ?? throw new ArgumentException("Users are required.");

        Assignments.Clear();
        foreach (var uid in ids)
            Assignments.Add(new SurveyAssignment(Id, uid));
    }
}