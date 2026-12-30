namespace Primer.Application.Common;

public sealed class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}

public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}

public sealed class InvalidRequestException : Exception
{
    public InvalidRequestException(string message) : base(message)
    {
    }
}
