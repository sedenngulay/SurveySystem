using SurveySystem.Application.Contracts.Surveys;
using SurveySystem.Domain.Entities;

public static class SurveyMappings
{
    public static SurveyDetailResponse ToResponseBase(this Survey survey)
    {
        return new SurveyDetailResponse
        {
            Id = survey.Id,
            Title = survey.Title,
            Description = survey.Description,
            StartDate = survey.StartDate,
            EndDate = survey.EndDate,
            IsActive = survey.IsActive,

            Questions = survey.Questions
                .OrderBy(x => x.Order)
                .Select(x => new SurveyDetailQuestionResponse
                {
                    Id = x.QuestionId,
                })
                .ToList(),

            AssignedUsers = new List<SurveyAssignedUserResponse>()
        };
    }
}