using Primer.Domain.Notes;

namespace Primer.Application.Notes;

public interface INoteRepository
{
    Task<Note?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Note>> ListForCohortAsync(Guid cohortId, CancellationToken cancellationToken);
    Task AddAsync(Note note, CancellationToken cancellationToken);
    Task SaveAsync(CancellationToken cancellationToken);
}
