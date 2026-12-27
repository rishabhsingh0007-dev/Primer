namespace Primer.Application.Questions;

public sealed class DuplicateQuestionException : Exception
{
    public DuplicateQuestionException() : base("This question was already asked in this cohort.")
    {
    }
}
