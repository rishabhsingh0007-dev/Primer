using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Cohorts;

namespace Primer.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cohorts")]
public sealed class CohortsController : ControllerBase
{
    private readonly ICohortService _cohorts;

    public CohortsController(ICohortService cohorts)
    {
        _cohorts = cohorts;
    }

    [HttpPost]
    public async Task<ActionResult<CohortView>> Create(CohortRequest request, CancellationToken cancellationToken)
    {
        var cohort = await _cohorts.CreateAsync(CurrentUser.Id(User), CurrentUser.Role(User), request.Name, request.Description, request.StartDate, request.EndDate, cancellationToken);
        return Created($"/api/cohorts/{cohort.Id}", cohort);
    }

    [HttpPut("{cohortId:guid}")]
    public async Task<ActionResult<CohortView>> Update(Guid cohortId, CohortRequest request, CancellationToken cancellationToken)
    {
        var cohort = await _cohorts.UpdateAsync(CurrentUser.Role(User), cohortId, request.Name, request.Description, request.StartDate, request.EndDate, cancellationToken);
        return Ok(cohort);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CohortView>>> List(CancellationToken cancellationToken)
    {
        return Ok(await _cohorts.ListAsync(CurrentUser.Id(User), CurrentUser.Role(User), cancellationToken));
    }

    [HttpGet("{cohortId:guid}")]
    public async Task<ActionResult<CohortView>> Get(Guid cohortId, CancellationToken cancellationToken)
    {
        return Ok(await _cohorts.GetAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, cancellationToken));
    }

    [HttpPost("{cohortId:guid}/members")]
    public async Task<IActionResult> AddMember(Guid cohortId, MemberRequest request, CancellationToken cancellationToken)
    {
        await _cohorts.AddMemberAsync(CurrentUser.Role(User), cohortId, request.UserId, request.MembershipRole, cancellationToken);
        return Ok(new { message = "Member added" });
    }

    [HttpDelete("{cohortId:guid}/members/{userId:guid}")]
    public async Task<IActionResult> RemoveMember(Guid cohortId, Guid userId, CancellationToken cancellationToken)
    {
        await _cohorts.RemoveMemberAsync(CurrentUser.Role(User), cohortId, userId, cancellationToken);
        return Ok(new { message = "Member removed" });
    }

    [HttpPatch("{cohortId:guid}/open")]
    public async Task<IActionResult> Open(Guid cohortId, CancellationToken cancellationToken)
    {
        await _cohorts.OpenAsync(CurrentUser.Role(User), cohortId, cancellationToken);
        return Ok(new { message = "Cohort opened" });
    }

    [HttpPatch("{cohortId:guid}/close")]
    public async Task<IActionResult> Close(Guid cohortId, CancellationToken cancellationToken)
    {
        await _cohorts.CloseAsync(CurrentUser.Role(User), cohortId, cancellationToken);
        return Ok(new { message = "Cohort closed" });
    }

    [HttpPatch("{cohortId:guid}/archive")]
    public async Task<IActionResult> Archive(Guid cohortId, CancellationToken cancellationToken)
    {
        await _cohorts.ArchiveAsync(CurrentUser.Role(User), cohortId, cancellationToken);
        return Ok(new { message = "Cohort archived" });
    }
}

public sealed record CohortRequest(string Name, string Description, DateOnly StartDate, DateOnly EndDate);

public sealed record MemberRequest(Guid UserId, string MembershipRole);
