using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Auth;
using Primer.Application.Common;
using Primer.Domain.Users;

namespace Primer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserRepository _users;

    public UsersController(IUserRepository users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> FindByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        if (CurrentUser.Role(User) != UserRole.Admin)
            throw new ForbiddenException("Only an admin can look up users.");

        var user = await _users.FindByEmailAsync(Primer.Domain.Users.User.NormaliseEmail(email), cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        return Ok(new { userId = user.Id, name = user.Name, email = user.Email, role = AuthService.ToApiRole(user.Role) });
    }
}
