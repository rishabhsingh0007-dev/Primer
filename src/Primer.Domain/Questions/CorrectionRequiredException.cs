namespace Primer.Domain.Questions;

public sealed class CorrectionRequiredException : Common.DomainException
{
    public CorrectionRequiredException()
        : base("A wrong verdict needs a correction.")
    {
    }
}
