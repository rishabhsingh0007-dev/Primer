using Primer.Application.Drafts;

namespace Primer.Infrastructure.Drafts;

public sealed class NullDraftSource : IAiDraftSource
{
    public Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult(new DraftResult(false, null, "none"));
    }
}
