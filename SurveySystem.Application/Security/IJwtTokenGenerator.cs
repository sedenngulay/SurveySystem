using SurveySystem.Domain.Entities;

namespace SurveySystem.Application.Security;

public interface IJwtTokenGenerator
{
    string Generate(User user);
}