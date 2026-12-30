using Primer.Domain.Notes;
using Primer.Domain.Questions;

namespace Primer.Domain.Tests;

public class QuestionRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 22, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Asking_rejects_a_short_question()
    {
        var act = () => Question.Ask(Guid.NewGuid(), Guid.NewGuid(), "too short", Now);

        Assert.Throws<QuestionTooShortException>(act);
    }

    [Fact]
    public void Normalise_treats_spacing_and_case_as_the_same_question()
    {
        var left = QuestionText.Normalise("What is 404?");
        var right = QuestionText.Normalise("  what   is 404? ");

        Assert.Equal(left, right);
    }

    [Fact]
    public void Agree_stores_the_draft_as_the_accepted_answer()
    {
        var question = Asked();
        question.RecordDraft("404 means not found.", "test-model", Now);

        question.Agree(Guid.NewGuid(), comment: null, Now);

        Assert.Equal(QuestionStatus.Agreed, question.Status);
        Assert.Equal(VerdictType.Agree, question.Verdict!.Type);
    }

    [Fact]
    public void Wrong_without_a_correction_is_rejected()
    {
        var question = ReadyForVerdict();

        var act = () => question.MarkWrong(Guid.NewGuid(), "   ", Now);

        Assert.Throws<CorrectionRequiredException>(act);
    }

    [Fact]
    public void Wrong_stores_the_correction()
    {
        var question = ReadyForVerdict();

        question.MarkWrong(Guid.NewGuid(), "Check the id and the route.", Now);

        Assert.Equal(QuestionStatus.Wrong, question.Status);
        Assert.Equal("Check the id and the route.", question.Verdict!.Correction);
    }

    [Fact]
    public void Out_of_scope_allows_a_label_with_no_remark()
    {
        var question = ReadyForVerdict();

        question.MarkOutOfScope(Guid.NewGuid(), remark: null, shortAnswer: null, Now);

        Assert.Equal(QuestionStatus.OutOfScope, question.Status);
        Assert.Null(question.Verdict!.Remark);
    }

    [Fact]
    public void Out_of_scope_keeps_a_short_remark()
    {
        var question = ReadyForVerdict();

        question.MarkOutOfScope(Guid.NewGuid(), "Next session.", "AI skipped 500.", Now);

        Assert.Equal("Next session. AI skipped 500.", question.Verdict!.Remark);
    }

    [Fact]
    public void A_second_verdict_is_rejected()
    {
        var question = ReadyForVerdict();
        question.Agree(Guid.NewGuid(), null, Now);

        var act = () => question.MarkWrong(Guid.NewGuid(), "Too late.", Now);

        Assert.Throws<QuestionAlreadyJudgedException>(act);
    }

    [Fact]
    public void A_judged_question_cannot_be_edited()
    {
        var question = ReadyForVerdict();
        question.Agree(Guid.NewGuid(), null, Now);

        var act = () => question.Revise("What should I check after a 404?");

        Assert.Throws<QuestionAlreadyJudgedException>(act);
    }

    [Fact]
    public void A_published_note_can_be_edited()
    {
        var note = Note.Create(Guid.NewGuid(), Guid.NewGuid(), "HTTP", "404 means not found.", Now);
        note.Publish();

        note.Revise("HTTP status codes", "404 means the resource was not found.");

        Assert.Equal("HTTP status codes", note.Title);
        Assert.True(note.IsInAiPack());
    }

    [Fact]
    public void An_archived_note_cannot_be_edited()
    {
        var note = Note.Create(Guid.NewGuid(), Guid.NewGuid(), "HTTP", "404 means not found.", Now);
        note.Publish();
        note.Archive();

        var act = () => note.Revise("HTTP", "Changed.");

        Assert.Throws<NoteLifecycleException>(act);
    }

    [Fact]
    public void A_failed_draft_still_reaches_the_mentor_queue()
    {
        var question = Asked();

        question.ContinueWithoutDraft();

        Assert.Equal(QuestionStatus.NeedsVerdict, question.Status);
        Assert.Empty(question.Drafts);
    }

    private static Question Asked()
    {
        return Question.Ask(Guid.NewGuid(), Guid.NewGuid(), "What does HTTP 404 mean?", Now);
    }

    private static Question ReadyForVerdict()
    {
        var question = Asked();
        question.RecordDraft("A draft.", "test-model", Now);
        return question;
    }
}
