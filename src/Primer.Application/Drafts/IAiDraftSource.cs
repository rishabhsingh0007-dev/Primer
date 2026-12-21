namespace Primer.Application.Drafts;

public interface IAiDraftSource
{
    Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken);
}

public sealed record DraftRequest(string Question, IReadOnlyList<string> PublishedNotes);

public sealed record DraftResult(bool Succeeded, string? Body, string Model);
