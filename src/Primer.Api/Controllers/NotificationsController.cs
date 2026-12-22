using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Activity;

namespace Primer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly IActivityLog _activity;

    public NotificationsController(IActivityLog activity)
    {
        _activity = activity;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotificationView>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _activity.ListAsync(CurrentUser.Id(User), cancellationToken));
    }
}
