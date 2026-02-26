namespace SurveySystem.Domain.Entities;

public class SurveyResponse
{
    public Guid Id { get; private set; }

    public Guid SurveyId { get; private set; }
    public Guid UserId { get; private set; }

    public DateTime SubmittedAt { get; private set; }

    public ICollection<SurveyAnswer> Answers { get; private set; } = new List<SurveyAnswer>();

    private SurveyResponse() { }

    public SurveyResponse(Guid surveyId, Guid userId)
    {
        if (surveyId == Guid.Empty) throw new ArgumentException("SurveyId is required.", nameof(surveyId));
        if (userId == Guid.Empty) throw new ArgumentException("UserId is required.", nameof(userId));

        Id = Guid.NewGuid();
        SurveyId = surveyId;
        UserId = userId;
        SubmittedAt = DateTime.UtcNow;
    }
}