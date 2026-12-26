using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Application.Auth;
using System.Security.Claims;

namespace Primer.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        await _auth.RegisterAsync(request.Name, request.Email, request.Password, request.Role, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, new { message = "User registered successfully" });
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _auth.LoginAsync(request.Email, request.Password, cancellationToken);
        return Ok(new LoginResponse(result.Token, result.UserId, result.Name, result.Email, result.Role));
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<ProfileResponse>> Me(CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var profile = await _auth.GetProfileAsync(userId, cancellationToken);
        return Ok(new ProfileResponse(profile.UserId, profile.Name, profile.Email, profile.Role));
    }
}

public sealed record RegisterRequest(string Name, string Email, string Password, string Role);

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(string Token, Guid UserId, string Name, string Email, string Role);

public sealed record ProfileResponse(Guid UserId, string Name, string Email, string Role);
