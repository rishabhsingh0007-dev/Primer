namespace Primer.Domain.Users;

public sealed class AdminRegistrationNotAllowedException : Common.DomainException
{
    public AdminRegistrationNotAllowedException()
        : base("Public registration cannot create an administrator.")
    {
    }
}
