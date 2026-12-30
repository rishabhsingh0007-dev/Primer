using Primer.Domain.Cohorts;

namespace Primer.Application.Cohorts;

public interface ICohortRepository
{
    Task<Cohort?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Cohort>> ListAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<Cohort>> ListForUserAsync(Guid userId, CancellationToken cancellationToken);
    Task AddAsync(Cohort cohort, CancellationToken cancellationToken);
    Task SaveAsync(CancellationToken cancellationToken);
}
