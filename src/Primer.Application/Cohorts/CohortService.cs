using Primer.Application.Activity;
using Primer.Application.Auth;
using Primer.Application.Common;
using Primer.Domain.Cohorts;
using Primer.Domain.Users;

namespace Primer.Application.Cohorts;

public sealed class CohortService : ICohortService
{
    private readonly ICohortRepository _cohorts;
    private readonly IUserRepository _users;
    private readonly IActivityLog _activity;
    private readonly IClock _clock;

    public CohortService(ICohortRepository cohorts, IUserRepository users, IActivityLog activity, IClock clock)
    {
        _cohorts = cohorts;
        _users = users;
        _activity = activity;
        _clock = clock;
    }

    public async Task<CohortView> CreateAsync(Guid actorId, UserRole actorRole, string name, string description, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = Cohort.Create(name, description, startDate, endDate, _clock.UtcNow);
        await _cohorts.AddAsync(cohort, cancellationToken);
        await _cohorts.SaveAsync(cancellationToken);
        return CohortView.From(cohort);
    }

    public async Task<CohortView> UpdateAsync(UserRole actorRole, Guid cohortId, string name, string description, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = await RequireCohort(cohortId, cancellationToken);
        cohort.Update(name, description, startDate, endDate);
        await _cohorts.SaveAsync(cancellationToken);
        return CohortView.From(cohort);
    }

    public async Task AddMemberAsync(UserRole actorRole, Guid cohortId, Guid userId, string membershipRole, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = await RequireCohort(cohortId, cancellationToken);
        var user = await _users.FindByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        var role = ParseMembershipRole(membershipRole);
        if (role == MembershipRole.Mentor && user.Role != UserRole.Mentor)
            throw new ForbiddenException("Only a mentor account can be assigned as a mentor.");
        if (role == MembershipRole.Mentee && user.Role != UserRole.Mentee)
            throw new ForbiddenException("Only a mentee account can be assigned as a mentee.");

        cohort.AddMember(userId, role, _clock.UtcNow);
        await _cohorts.SaveAsync(cancellationToken);
        await _activity.AuditAsync(userId, "MemberAdded", cohortId.ToString(), cancellationToken);
    }

    public async Task RemoveMemberAsync(UserRole actorRole, Guid cohortId, Guid userId, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = await RequireCohort(cohortId, cancellationToken);
        cohort.RemoveMember(userId);
        await _cohorts.SaveAsync(cancellationToken);
        await _activity.AuditAsync(userId, "MemberRemoved", cohortId.ToString(), cancellationToken);
    }

    public async Task OpenAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = await RequireCohort(cohortId, cancellationToken);
        cohort.Open();
        await _cohorts.SaveAsync(cancellationToken);
    }

    public async Task CloseAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = await RequireCohort(cohortId, cancellationToken);
        cohort.Close();
        await _cohorts.SaveAsync(cancellationToken);
        await _activity.AuditAsync(cohortId, "CohortClosed", cohortId.ToString(), cancellationToken);
        foreach (var member in cohort.Members.Where(item => item.IsActive))
            await _activity.NotifyAsync(member.UserId, "CohortClosed", "This cohort is closed. Old threads stay readable.", cancellationToken);
    }

    public async Task ArchiveAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        RequireAdmin(actorRole);
        var cohort = await RequireCohort(cohortId, cancellationToken);
        cohort.Archive();
        await _cohorts.SaveAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CohortView>> ListAsync(Guid actorId, UserRole actorRole, CancellationToken cancellationToken)
    {
        var cohorts = actorRole == UserRole.Admin
            ? await _cohorts.ListAllAsync(cancellationToken)
            : await _cohorts.ListForUserAsync(actorId, cancellationToken);

        return cohorts.Select(CohortView.From).ToList();
    }

    public async Task<CohortView> GetAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        var cohort = await RequireCohort(cohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMember(actorId))
            throw new ForbiddenException("You can see only cohorts you belong to.");

        return CohortView.From(cohort);
    }

    public async Task<Cohort> RequireVisibleCohort(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        var cohort = await RequireCohort(cohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMember(actorId))
            throw new ForbiddenException("You can see only cohorts you belong to.");

        return cohort;
    }

    private async Task<Cohort> RequireCohort(Guid cohortId, CancellationToken cancellationToken)
    {
        return await _cohorts.FindAsync(cohortId, cancellationToken)
            ?? throw new NotFoundException("Cohort was not found.");
    }

    private static void RequireAdmin(UserRole role)
    {
        if (role != UserRole.Admin)
            throw new ForbiddenException("Only an admin can manage cohorts.");
    }

    private static MembershipRole ParseMembershipRole(string role)
    {
        if (string.Equals(role, "MENTEE", StringComparison.OrdinalIgnoreCase))
            return MembershipRole.Mentee;
        if (string.Equals(role, "MENTOR", StringComparison.OrdinalIgnoreCase))
            return MembershipRole.Mentor;

        throw new ForbiddenException("Membership role must be MENTEE or MENTOR.");
    }
}

public sealed record CohortView(
    Guid Id,
    string Name,
    string Description,
    string Status,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<MemberView> Members)
{
    public static CohortView From(Cohort cohort)
    {
        return new CohortView(
            cohort.Id,
            cohort.Name,
            cohort.Description,
            cohort.Status.ToString().ToUpperInvariant(),
            cohort.StartDate,
            cohort.EndDate,
            cohort.Members.Where(member => member.IsActive)
                .Select(member => new MemberView(member.UserId, member.Role.ToString().ToUpperInvariant()))
                .ToList());
    }
}

public sealed record MemberView(Guid UserId, string MembershipRole);
