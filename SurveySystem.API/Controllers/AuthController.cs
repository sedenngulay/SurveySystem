using Microsoft.AspNetCore.Mvc;
using SurveySystem.Application.Services;

namespace SurveySystem.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    public AuthController(IAuthService auth) => _auth = auth;

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken ct)
    {
        var res = await _auth.LoginAsync(request, ct);
        if (res == null) return Unauthorized("Email or password incorrect");
        return res;
    }
}
