using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Activity;
using Primer.Application.Common;
using Primer.Domain.Users;

namespace Primer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/audit")]
public sealed class AuditController : ControllerBase
{
    private readonly IActivityLog _activity;

    public AuditController(IActivityLog activity)
    {
        _activity = activity;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AuditView>>> List(CancellationToken cancellationToken)
    {
        if (CurrentUser.Role(User) != UserRole.Admin)
            throw new ForbiddenException("Only an admin can read the audit log.");

        return Ok(await _activity.ListAuditAsync(cancellationToken));
    }
}
