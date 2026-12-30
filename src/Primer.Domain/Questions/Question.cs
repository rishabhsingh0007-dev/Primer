namespace Primer.Domain.Questions;

public sealed class Question
{
    private readonly List<AiDraft> _drafts = [];

    public Guid Id { get; private set; }
    public Guid CohortId { get; private set; }
    public Guid MenteeId { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string NormalisedText { get; private set; } = string.Empty;
    public QuestionStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public MentorVerdict? Verdict { get; private set; }

    public IReadOnlyCollection<AiDraft> Drafts => _drafts;

    private Question()
    {
    }

    public static Question Ask(Guid cohortId, Guid menteeId, string text, DateTimeOffset createdAt)
    {
        QuestionText.EnsureLongEnough(text);
        return new Question
        {
            Id = Guid.CreateVersion7(),
            CohortId = cohortId,
            MenteeId = menteeId,
            Text = text.Trim(),
            NormalisedText = QuestionText.Normalise(text),
            Status = QuestionStatus.WaitingForDraft,
            CreatedAt = createdAt
        };
    }

    public void Revise(string text)
    {
        EnsureStillOpen();
        QuestionText.EnsureLongEnough(text);
        Text = text.Trim();
        NormalisedText = QuestionText.Normalise(text);
    }

    public void RecordDraft(string body, string model, DateTimeOffset createdAt)
    {
        EnsureStillOpen();
        _drafts.Add(AiDraft.Create(Id, body, model, createdAt));
        Status = QuestionStatus.NeedsVerdict;
    }

    public void ContinueWithoutDraft()
    {
        EnsureStillOpen();
        Status = QuestionStatus.NeedsVerdict;
    }

    public void Agree(Guid mentorId, string? comment, DateTimeOffset createdAt)
    {
        EnsureAwaitingVerdict();
        Verdict = MentorVerdict.Agree(Id, mentorId, comment, createdAt);
        Status = QuestionStatus.Agreed;
    }

    public void MarkWrong(Guid mentorId, string correction, DateTimeOffset createdAt)
    {
        EnsureAwaitingVerdict();
        Verdict = MentorVerdict.Wrong(Id, mentorId, correction, createdAt);
        Status = QuestionStatus.Wrong;
    }

    public void MarkOutOfScope(Guid mentorId, string? remark, string? shortAnswer, DateTimeOffset createdAt)
    {
        EnsureAwaitingVerdict();
        Verdict = MentorVerdict.OutOfScope(Id, mentorId, remark, shortAnswer, createdAt);
        Status = QuestionStatus.OutOfScope;
    }

    private void EnsureStillOpen()
    {
        if (Verdict is not null || Status is QuestionStatus.Agreed or QuestionStatus.Wrong or QuestionStatus.OutOfScope)
            throw new QuestionAlreadyJudgedException();
    }

    private void EnsureAwaitingVerdict()
    {
        if (Verdict is not null)
            throw new QuestionAlreadyJudgedException();

        if (Status != QuestionStatus.NeedsVerdict)
            throw new QuestionNotReadyException();
    }
}
