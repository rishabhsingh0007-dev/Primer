using Primer.Domain.Questions;

namespace Primer.Application.Questions;

public sealed record QuestionView(
    Guid Id,
    Guid CohortId,
    string Text,
    string Status,
    string? Draft,
    string? DraftModel,
    string? Verdict,
    string? Correction,
    string? Remark)
{
    public static QuestionView From(Question question, bool includeDraft)
    {
        var latest = question.Drafts.OrderByDescending(draft => draft.CreatedAt).FirstOrDefault();
        return new QuestionView(
            question.Id,
            question.CohortId,
            question.Text,
            ToApiStatus(question.Status),
            includeDraft ? latest?.Body : null,
            includeDraft ? latest?.Model : null,
            ToApiVerdict(question.Verdict?.Type),
            question.Verdict?.Correction,
            question.Verdict?.Remark);
    }

    private static string ToApiStatus(QuestionStatus status) => status switch
    {
        QuestionStatus.WaitingForDraft => "WAITING_FOR_DRAFT",
        QuestionStatus.NeedsVerdict => "NEEDS_VERDICT",
        QuestionStatus.Agreed => "AGREED",
        QuestionStatus.Wrong => "WRONG",
        QuestionStatus.OutOfScope => "OUT_OF_SCOPE",
        _ => status.ToString().ToUpperInvariant()
    };

    private static string? ToApiVerdict(VerdictType? type) => type switch
    {
        VerdictType.Agree => "AGREE",
        VerdictType.Wrong => "WRONG",
        VerdictType.OutOfScope => "OUT_OF_SCOPE",
        null => null,
        _ => type.ToString()?.ToUpperInvariant()
    };
}
