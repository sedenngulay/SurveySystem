namespace SurveySystem.Domain.Entities;

public class SurveyAssignment
{
    public Guid SurveyId { get; private set; }
    public Guid UserId { get; private set; }
    public DateTime AssignedAt { get; private set; }

    private SurveyAssignment() { }

    public SurveyAssignment(Guid surveyId, Guid userId)
    {
        SurveyId = surveyId;
        UserId = userId;
        AssignedAt = DateTime.UtcNow;
    }
}