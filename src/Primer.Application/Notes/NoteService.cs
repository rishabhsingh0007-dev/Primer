using Primer.Application.Cohorts;
using Primer.Application.Common;
using Primer.Domain.Notes;
using Primer.Domain.Users;

namespace Primer.Application.Notes;

public sealed class NoteService : INoteService
{
    private readonly INoteRepository _notes;
    private readonly ICohortService _cohorts;
    private readonly IClock _clock;

    public NoteService(INoteRepository notes, ICohortService cohorts, IClock clock)
    {
        _notes = notes;
        _cohorts = cohorts;
        _clock = clock;
    }

    public async Task<NoteView> CreateAsync(Guid actorId, UserRole actorRole, Guid cohortId, string title, string body, CancellationToken cancellationToken)
    {
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, cohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an assigned mentor can add a note.");

        var note = Note.Create(cohortId, actorId, title, body, _clock.UtcNow);
        await _notes.AddAsync(note, cancellationToken);
        await _notes.SaveAsync(cancellationToken);
        return NoteView.From(note);
    }

    public async Task<NoteView> UpdateAsync(Guid actorId, UserRole actorRole, Guid noteId, string title, string body, CancellationToken cancellationToken)
    {
        var note = await RequireNote(noteId, cancellationToken);
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, note.CohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an assigned mentor can edit a note.");

        note.Revise(title, body);
        await _notes.SaveAsync(cancellationToken);
        return NoteView.From(note);
    }

    public async Task PublishAsync(Guid actorId, UserRole actorRole, Guid noteId, CancellationToken cancellationToken)
    {
        var note = await RequireNote(noteId, cancellationToken);
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, note.CohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an assigned mentor can publish a note.");

        note.Publish();
        await _notes.SaveAsync(cancellationToken);
    }

    public async Task ArchiveAsync(Guid actorId, UserRole actorRole, Guid noteId, CancellationToken cancellationToken)
    {
        var note = await RequireNote(noteId, cancellationToken);
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, note.CohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an assigned mentor can archive a note.");

        note.Archive();
        await _notes.SaveAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NoteView>> ListAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, cohortId, cancellationToken);
        var notes = await _notes.ListForCohortAsync(cohortId, cancellationToken);
        var canSeeDrafts = actorRole == UserRole.Admin || cohort.HasActiveMentor(actorId);

        return notes
            .Where(note => canSeeDrafts || note.Status == NoteStatus.Published)
            .Select(NoteView.From)
            .ToList();
    }

    private async Task<Note> RequireNote(Guid noteId, CancellationToken cancellationToken)
    {
        return await _notes.FindAsync(noteId, cancellationToken)
            ?? throw new NotFoundException("Note was not found.");
    }
}

public sealed record NoteView(Guid Id, Guid CohortId, string Title, string Body, string Status)
{
    public static NoteView From(Note note)
    {
        return new NoteView(note.Id, note.CohortId, note.Title, note.Body, note.Status.ToString().ToUpperInvariant());
    }
}
