using Primer.Domain.Cohorts;
using Primer.Domain.Users;

namespace Primer.Application.Cohorts;

public interface ICohortService
{
    Task<CohortView> CreateAsync(Guid actorId, UserRole actorRole, string name, string description, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);
    Task<CohortView> UpdateAsync(UserRole actorRole, Guid cohortId, string name, string description, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken);
    Task AddMemberAsync(UserRole actorRole, Guid cohortId, Guid userId, string membershipRole, CancellationToken cancellationToken);
    Task RemoveMemberAsync(UserRole actorRole, Guid cohortId, Guid userId, CancellationToken cancellationToken);
    Task OpenAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
    Task CloseAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
    Task ArchiveAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
    Task<IReadOnlyList<CohortView>> ListAsync(Guid actorId, UserRole actorRole, CancellationToken cancellationToken);
    Task<CohortView> GetAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
    Task<Cohort> RequireVisibleCohort(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
}
