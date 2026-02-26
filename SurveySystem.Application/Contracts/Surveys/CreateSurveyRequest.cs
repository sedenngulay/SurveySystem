namespace SurveySystem.Application.Contracts.Surveys;

public record CreateSurveyRequest(
    string Title,
    string? Description,
    DateTime StartDate,
    DateTime EndDate,
    bool IsActive,
    List<Guid> QuestionIdsInOrder,
    List<Guid> AssignedUserIds
);