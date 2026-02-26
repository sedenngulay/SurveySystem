namespace SurveySystem.Application.Contracts.Surveys;

public sealed class SurveyDetailResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = null!;
    public string? Description { get; init; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsActive { get; set; }

    public int AssignedUserCount { get; set; }
    public int QuestionCount { get; set; }

    public IReadOnlyList<SurveyDetailQuestionResponse> Questions { get; init; }
        = Array.Empty<SurveyDetailQuestionResponse>();

    public IReadOnlyList<SurveyAssignedUserResponse> AssignedUsers { get; init; }
        = Array.Empty<SurveyAssignedUserResponse>();
}

public sealed class SurveyAssignedUserResponse
{
    public Guid Id { get; init; }
    public string Email { get; init; } = null!;
}

public sealed class SurveyDetailQuestionResponse
{
    public Guid Id { get; init; }
    public string Text { get; init; } = null!;

    public IReadOnlyList<SurveyDetailOptionResponse> Options { get; init; }
        = Array.Empty<SurveyDetailOptionResponse>();
}

public sealed class SurveyDetailOptionResponse
{
    public Guid Id { get; init; }
    public string Text { get; init; } = null!;
    public int Order { get; init; }
}
