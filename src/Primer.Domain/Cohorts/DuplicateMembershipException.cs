namespace Primer.Domain.Cohorts;

public sealed class DuplicateMembershipException : Common.DomainException
{
    public DuplicateMembershipException()
        : base("That person is already in this cohort.")
    {
    }
}
