using Primer.Domain.Common;

namespace Primer.Domain.Cohorts;

public sealed class Cohort
{
    private readonly List<Membership> _members = [];

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public CohortStatus Status { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public IReadOnlyCollection<Membership> Members => _members;

    private Cohort()
    {
    }

    public static Cohort Create(string name, string description, DateOnly startDate, DateOnly endDate, DateTimeOffset createdAt)
    {
        if (endDate < startDate)
            throw new CohortLifecycleException("The cohort end date cannot be before the start date.");

        return new Cohort
        {
            Id = Guid.CreateVersion7(),
            Name = Guard.RequiredText(name, "Cohort name"),
            Description = description?.Trim() ?? string.Empty,
            Status = CohortStatus.Draft,
            StartDate = startDate,
            EndDate = endDate,
            CreatedAt = createdAt
        };
    }

    public void Update(string name, string description, DateOnly startDate, DateOnly endDate)
    {
        if (Status == CohortStatus.Archived)
            throw new CohortLifecycleException("An archived cohort cannot be updated.");

        if (endDate < startDate)
            throw new CohortLifecycleException("The cohort end date cannot be before the start date.");

        Name = Guard.RequiredText(name, "Cohort name");
        Description = description?.Trim() ?? string.Empty;
        StartDate = startDate;
        EndDate = endDate;
    }

    public Membership AddMember(Guid userId, MembershipRole role, DateTimeOffset joinedAt)
    {
        var existing = _members.FirstOrDefault(member => member.UserId == userId);
        if (existing is not null && existing.IsActive)
            throw new DuplicateMembershipException();

        if (existing is not null)
        {
            existing.Rejoin(role, joinedAt);
            return existing;
        }

        var membership = Membership.Create(Id, userId, role, joinedAt);
        _members.Add(membership);
        return membership;
    }

    public void RemoveMember(Guid userId)
    {
        var membership = _members.FirstOrDefault(member => member.IsActive && member.UserId == userId)
            ?? throw new CohortLifecycleException("That user is not an active member of this cohort.");

        membership.Remove();
    }

    public bool HasActiveMember(Guid userId)
    {
        return _members.Any(member => member.IsActive && member.UserId == userId);
    }

    public bool HasActiveMentor(Guid userId)
    {
        return _members.Any(member => member.IsActive && member.UserId == userId && member.Role == MembershipRole.Mentor);
    }

    public bool HasActiveMentee(Guid userId)
    {
        return _members.Any(member => member.IsActive && member.UserId == userId && member.Role == MembershipRole.Mentee);
    }

    public void Open()
    {
        if (Status != CohortStatus.Draft)
            throw new CohortLifecycleException("Only a draft cohort can be opened.");

        if (!_members.Any(member => member.IsActive && member.Role == MembershipRole.Mentor))
            throw new CohortLifecycleException("A cohort needs a mentor before it can open.");

        Status = CohortStatus.Open;
    }

    public void Close()
    {
        if (Status != CohortStatus.Open)
            throw new CohortLifecycleException("Only an open cohort can be closed.");

        Status = CohortStatus.Closed;
    }

    public void Archive()
    {
        if (Status is not (CohortStatus.Closed or CohortStatus.Open))
            throw new CohortLifecycleException("Only an open or closed cohort can be archived.");

        Status = CohortStatus.Archived;
    }

    public void EnsureAcceptsQuestions()
    {
        if (Status != CohortStatus.Open)
            throw new CohortLifecycleException("Questions are accepted only while the cohort is open.");
    }
}
