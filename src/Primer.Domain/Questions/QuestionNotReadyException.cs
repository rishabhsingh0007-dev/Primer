namespace Primer.Domain.Questions;

public sealed class QuestionNotReadyException : Common.DomainException
{
    public QuestionNotReadyException()
        : base("A verdict waits until the question is in the mentor queue.")
    {
    }
}
