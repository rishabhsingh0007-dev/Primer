using Microsoft.EntityFrameworkCore;
using Primer.Application.Notes;
using Primer.Domain.Notes;

namespace Primer.Infrastructure.Persistence;

public sealed class NoteRepository : INoteRepository
{
    private readonly PrimerDbContext _db;

    public NoteRepository(PrimerDbContext db)
    {
        _db = db;
    }

    public Task<Note?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Notes.FirstOrDefaultAsync(note => note.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Note>> ListForCohortAsync(Guid cohortId, CancellationToken cancellationToken)
    {
        return await _db.Notes.Where(note => note.CohortId == cohortId).OrderBy(note => note.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Note note, CancellationToken cancellationToken)
    {
        await _db.Notes.AddAsync(note, cancellationToken);
    }

    public Task SaveAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
