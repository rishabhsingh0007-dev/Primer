using Primer.Application.Drafts;

namespace Primer.Infrastructure.Drafts;

public sealed class NotesDraftSource : IAiDraftSource
{
    public Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
    {
        if (request.PublishedNotes.Count == 0)
            return Task.FromResult(new DraftResult(false, null, "notes-pack"));

        var notes = string.Join("\n\n", request.PublishedNotes);
        var body =
            "Draft from this cohort's published notes. This is not the official answer.\n\n" +
            notes +
            "\n\nOn the question: " + request.Question +
            "\n\nStart with what the notes already say. If the question goes one step past the notes, the mentor will mark that in the verdict.";

        return Task.FromResult(new DraftResult(true, body, "notes-pack"));
    }
}
