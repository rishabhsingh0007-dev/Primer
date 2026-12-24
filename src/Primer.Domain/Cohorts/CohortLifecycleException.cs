namespace Primer.Domain.Cohorts;

public sealed class CohortLifecycleException : Common.DomainException
{
    public CohortLifecycleException(string message) : base(message)
    {
    }
}
