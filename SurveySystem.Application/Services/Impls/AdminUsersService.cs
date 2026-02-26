using SurveySystem.Domain.Aggregates;

namespace SurveySystem.Application.Services.Impl;

public sealed class AdminUsersService : IAdminUsersService
{
    private readonly IUserRepository _users;
    public AdminUsersService(IUserRepository users) => _users = users;

    public async Task<List<UserResponse>> ListAsync(CancellationToken ct = default)
    {
        var users = await _users.ListAsync(ct);
        return users.Select(u => new UserResponse
        {
            Id = u.Id,
            Email = u.Email,
            Role = u.Role.ToString()
        }).ToList();
    }
}
