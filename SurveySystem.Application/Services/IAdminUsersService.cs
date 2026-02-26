namespace SurveySystem.Application.Services;

public interface IAdminUsersService
{
    Task<List<UserResponse>> ListAsync(CancellationToken ct = default);
}
