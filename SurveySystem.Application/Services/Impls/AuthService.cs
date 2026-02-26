using SurveySystem.Application.Security;
using SurveySystem.Domain.Aggregates;

namespace SurveySystem.Application.Services.Impl;

public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IJwtTokenGenerator _jwt;
    private readonly IPasswordService _password;

    public AuthService(IUserRepository users, IJwtTokenGenerator jwt, IPasswordService password)
    {
        _users = users;
        _jwt = jwt;
        _password = password;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _users.GetByEmailAsync(request.Email, ct);
        if (user == null || !_password.Verify(user.PasswordHash, request.Password))
            return null;

        return new LoginResponse { Token = _jwt.Generate(user) };
    }
}