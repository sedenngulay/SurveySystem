namespace SurveySystem.Application.Security;

public interface IPasswordService
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}