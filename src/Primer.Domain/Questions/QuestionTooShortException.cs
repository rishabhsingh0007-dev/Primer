namespace Primer.Domain.Questions;

public sealed class QuestionTooShortException : Common.DomainException
{
    public QuestionTooShortException()
        : base($"A question needs at least {QuestionText.MinimumLength} characters.")
    {
    }
}
