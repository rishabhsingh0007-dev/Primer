namespace Primer.Domain.Questions;

public enum QuestionStatus
{
    WaitingForDraft = 1,
    NeedsVerdict = 2,
    Agreed = 3,
    Wrong = 4,
    OutOfScope = 5
}
