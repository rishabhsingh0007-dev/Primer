using Primer.Domain.Users;

namespace Primer.Application.Notes;

public interface INoteService
{
    Task<NoteView> CreateAsync(Guid actorId, UserRole actorRole, Guid cohortId, string title, string body, CancellationToken cancellationToken);
    Task<NoteView> UpdateAsync(Guid actorId, UserRole actorRole, Guid noteId, string title, string body, CancellationToken cancellationToken);
    Task PublishAsync(Guid actorId, UserRole actorRole, Guid noteId, CancellationToken cancellationToken);
    Task ArchiveAsync(Guid actorId, UserRole actorRole, Guid noteId, CancellationToken cancellationToken);
    Task<IReadOnlyList<NoteView>> ListAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
}
