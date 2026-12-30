namespace Primer.Domain.Questions;

public sealed class QuestionAlreadyJudgedException : Common.DomainException
{
    public QuestionAlreadyJudgedException()
        : base("This question already has a verdict.")
    {
    }
}
