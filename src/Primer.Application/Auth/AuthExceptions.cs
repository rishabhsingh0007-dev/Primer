namespace Primer.Application.Auth;

public sealed class DuplicateEmailException : Exception
{
    public DuplicateEmailException() : base("An account with this email already exists.")
    {
    }
}

public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException() : base("Email or password is incorrect.")
    {
    }
}

public sealed class WeakPasswordException : Exception
{
    public WeakPasswordException() : base("Password must be at least 8 characters.")
    {
    }
}

public sealed class InvalidRoleException : Exception
{
    public InvalidRoleException() : base("Role must be MENTEE or MENTOR.")
    {
    }
}
