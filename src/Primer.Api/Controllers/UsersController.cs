using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Activity;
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
    private readonly IActivityLog _activity;

    public UsersController(IUserRepository users, IActivityLog activity)
    {
        _users = users;
        _activity = activity;
    }

    [HttpGet]
    public async Task<IActionResult> FindByEmail([FromQuery] string email, CancellationToken cancellationToken)
    {
        if (CurrentUser.Role(User) != UserRole.Admin)
            throw new ForbiddenException("Only an admin can look up users.");

        var user = await _users.FindByEmailAsync(Primer.Domain.Users.User.NormaliseEmail(email), cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        return Ok(new { userId = user.Id, name = user.Name, email = user.Email, role = AuthService.ToApiRole(user.Role), disabled = user.IsDisabled });
    }

    [HttpPatch("{userId:guid}/disable")]
    public async Task<IActionResult> Disable(Guid userId, CancellationToken cancellationToken)
    {
        if (CurrentUser.Role(User) != UserRole.Admin)
            throw new ForbiddenException("Only an admin can disable a user.");

        if (CurrentUser.Id(User) == userId)
            throw new ForbiddenException("An admin cannot disable their own account.");

        var user = await _users.FindByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        if (user.Role == UserRole.Admin)
            throw new ForbiddenException("An admin account cannot be disabled.");

        user.Disable();
        await _users.SaveAsync(cancellationToken);
        await _activity.AuditAsync(CurrentUser.Id(User), "UserDisabled", user.Id.ToString(), cancellationToken);
        return Ok(new { message = "User disabled" });
    }
}
