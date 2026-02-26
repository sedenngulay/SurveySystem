public sealed class SubmitSurveyResponse
{
    public Guid SurveyId { get; init; }
    public Guid ResponseId { get; init; }
    public DateTime SubmittedAt { get; init; }
}