using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Primer.Api.Auth;
using Primer.Application.Notes;

namespace Primer.Api.Controllers;

[ApiController]
[Authorize]
public sealed class NotesController : ControllerBase
{
    private readonly INoteService _notes;

    public NotesController(INoteService notes)
    {
        _notes = notes;
    }

    [HttpPost("api/cohorts/{cohortId:guid}/notes")]
    public async Task<ActionResult<NoteView>> Create(Guid cohortId, NoteRequest request, CancellationToken cancellationToken)
    {
        var note = await _notes.CreateAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, request.Title, request.Body, cancellationToken);
        return Created($"/api/notes/{note.Id}", note);
    }

    [HttpGet("api/cohorts/{cohortId:guid}/notes")]
    public async Task<ActionResult<IReadOnlyList<NoteView>>> List(Guid cohortId, CancellationToken cancellationToken)
    {
        return Ok(await _notes.ListAsync(CurrentUser.Id(User), CurrentUser.Role(User), cohortId, cancellationToken));
    }

    [HttpPut("api/notes/{noteId:guid}")]
    public async Task<ActionResult<NoteView>> Update(Guid noteId, NoteRequest request, CancellationToken cancellationToken)
    {
        return Ok(await _notes.UpdateAsync(CurrentUser.Id(User), CurrentUser.Role(User), noteId, request.Title, request.Body, cancellationToken));
    }

    [HttpPatch("api/notes/{noteId:guid}/publish")]
    public async Task<IActionResult> Publish(Guid noteId, CancellationToken cancellationToken)
    {
        await _notes.PublishAsync(CurrentUser.Id(User), CurrentUser.Role(User), noteId, cancellationToken);
        return Ok(new { message = "Note published" });
    }

    [HttpPatch("api/notes/{noteId:guid}/archive")]
    public async Task<IActionResult> Archive(Guid noteId, CancellationToken cancellationToken)
    {
        await _notes.ArchiveAsync(CurrentUser.Id(User), CurrentUser.Role(User), noteId, cancellationToken);
        return Ok(new { message = "Note archived" });
    }
}

public sealed record NoteRequest(string Title, string Body);
