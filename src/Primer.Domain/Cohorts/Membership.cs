namespace Primer.Domain.Cohorts;

public sealed class Membership
{
    public Guid Id { get; private set; }
    public Guid CohortId { get; private set; }
    public Guid UserId { get; private set; }
    public MembershipRole Role { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset JoinedAt { get; private set; }

    private Membership()
    {
    }

    public static Membership Create(Guid cohortId, Guid userId, MembershipRole role, DateTimeOffset joinedAt)
    {
        if (cohortId == Guid.Empty)
            throw new CohortLifecycleException("A membership needs a cohort.");
        if (userId == Guid.Empty)
            throw new CohortLifecycleException("A membership needs a user.");

        return new Membership
        {
            Id = Guid.CreateVersion7(),
            CohortId = cohortId,
            UserId = userId,
            Role = role,
            IsActive = true,
            JoinedAt = joinedAt
        };
    }

    public void Remove()
    {
        IsActive = false;
    }

    public void Rejoin(MembershipRole role, DateTimeOffset joinedAt)
    {
        Role = role;
        IsActive = true;
        JoinedAt = joinedAt;
    }
}
