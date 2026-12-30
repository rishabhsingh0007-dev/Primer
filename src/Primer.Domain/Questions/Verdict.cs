using Primer.Domain.Common;

namespace Primer.Domain.Questions;

public sealed class MentorVerdict
{
    public Guid Id { get; private set; }
    public Guid QuestionId { get; private set; }
    public Guid MentorId { get; private set; }
    public VerdictType Type { get; private set; }
    public string? Correction { get; private set; }
    public string? Remark { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    private MentorVerdict()
    {
    }

    public static MentorVerdict Agree(Guid questionId, Guid mentorId, string? comment, DateTimeOffset createdAt)
    {
        return Create(questionId, mentorId, VerdictType.Agree, correction: null, remark: BlankToNull(comment), createdAt);
    }

    public static MentorVerdict Wrong(Guid questionId, Guid mentorId, string correction, DateTimeOffset createdAt)
    {
        if (string.IsNullOrWhiteSpace(correction))
            throw new CorrectionRequiredException();

        return Create(questionId, mentorId, VerdictType.Wrong, correction.Trim(), remark: null, createdAt);
    }

    public static MentorVerdict OutOfScope(Guid questionId, Guid mentorId, string? remark, string? shortAnswer, DateTimeOffset createdAt)
    {
        var combinedRemark = JoinRemark(remark, shortAnswer);
        return Create(questionId, mentorId, VerdictType.OutOfScope, correction: null, combinedRemark, createdAt);
    }

    private static MentorVerdict Create(
        Guid questionId,
        Guid mentorId,
        VerdictType type,
        string? correction,
        string? remark,
        DateTimeOffset createdAt)
    {
        if (mentorId == Guid.Empty)
            throw new RequiredTextException("Mentor");

        return new MentorVerdict
        {
            Id = Guid.CreateVersion7(),
            QuestionId = questionId,
            MentorId = mentorId,
            Type = type,
            Correction = correction,
            Remark = remark,
            CreatedAt = createdAt
        };
    }

    private static string? JoinRemark(string? remark, string? shortAnswer)
    {
        var parts = new[] { BlankToNull(remark), BlankToNull(shortAnswer) }
            .Where(part => part is not null);
        var joined = string.Join(" ", parts);
        return joined.Length == 0 ? null : joined;
    }

    private static string? BlankToNull(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
