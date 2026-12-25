using Microsoft.EntityFrameworkCore;
using Primer.Application.Cohorts;
using Primer.Domain.Cohorts;

namespace Primer.Infrastructure.Persistence;

public sealed class CohortRepository : ICohortRepository
{
    private readonly PrimerDbContext _db;

    public CohortRepository(PrimerDbContext db)
    {
        _db = db;
    }

    public Task<Cohort?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return _db.Cohorts.Include(cohort => cohort.Members).FirstOrDefaultAsync(cohort => cohort.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Cohort>> ListAllAsync(CancellationToken cancellationToken)
    {
        return await _db.Cohorts.Include(cohort => cohort.Members).OrderBy(cohort => cohort.Name).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Cohort>> ListForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _db.Cohorts
            .Include(cohort => cohort.Members)
            .Where(cohort => cohort.Members.Any(member => member.IsActive && member.UserId == userId))
            .OrderBy(cohort => cohort.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Cohort cohort, CancellationToken cancellationToken)
    {
        await _db.Cohorts.AddAsync(cohort, cancellationToken);
    }

    public Task SaveAsync(CancellationToken cancellationToken)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}
