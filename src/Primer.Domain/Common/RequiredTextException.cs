namespace Primer.Domain.Common;

public sealed class RequiredTextException : DomainException
{
    public RequiredTextException(string name)
        : base($"{name} is required.")
    {
    }
}
