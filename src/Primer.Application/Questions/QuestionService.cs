using Primer.Application.Activity;
using Primer.Application.Cohorts;
using Primer.Application.Common;
using Primer.Application.Drafts;
using Primer.Application.Notes;
using Primer.Domain.Cohorts;
using Primer.Domain.Questions;
using Primer.Domain.Users;

namespace Primer.Application.Questions;

public sealed class QuestionService : IQuestionService
{
    private readonly IQuestionRepository _questions;
    private readonly INoteRepository _notes;
    private readonly ICohortService _cohorts;
    private readonly IAiDraftSource _drafts;
    private readonly IActivityLog _activity;
    private readonly IClock _clock;

    public QuestionService(
        IQuestionRepository questions,
        INoteRepository notes,
        ICohortService cohorts,
        IAiDraftSource drafts,
        IActivityLog activity,
        IClock clock)
    {
        _questions = questions;
        _notes = notes;
        _cohorts = cohorts;
        _drafts = drafts;
        _activity = activity;
        _clock = clock;
    }

    public async Task<QuestionView> AskAsync(Guid actorId, UserRole actorRole, Guid cohortId, string text, CancellationToken cancellationToken)
    {
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, cohortId, cancellationToken);
        if (!cohort.HasActiveMentee(actorId))
            throw new ForbiddenException("Only an active mentee in this cohort can ask a question.");

        cohort.EnsureAcceptsQuestions();
        var normalised = QuestionText.Normalise(text);
        if (await _questions.FindByNormalisedTextAsync(cohortId, normalised, cancellationToken) is not null)
            throw new DuplicateQuestionException();

        var question = Question.Ask(cohortId, actorId, text, _clock.UtcNow);
        await _questions.AddAsync(question, cancellationToken);
        await TryDraftAsync(question, cancellationToken);
        await _questions.SaveAsync(cancellationToken);
        await _activity.AuditAsync(actorId, "QuestionPosted", question.Id.ToString(), cancellationToken);
        foreach (var mentor in cohort.Members.Where(member => member.IsActive && member.Role == MembershipRole.Mentor))
            await _activity.NotifyAsync(mentor.UserId, "QuestionPosted", "A mentee asked a question.", cancellationToken);
        return QuestionView.From(question, includeDraft: false);
    }

    public async Task<QuestionView> ReviseAsync(Guid actorId, Guid questionId, string text, CancellationToken cancellationToken)
    {
        var question = await RequireQuestion(questionId, cancellationToken);
        if (question.MenteeId != actorId)
            throw new ForbiddenException("Only the mentee who asked can edit this question.");

        var normalised = QuestionText.Normalise(text);
        var duplicate = await _questions.FindByNormalisedTextAsync(question.CohortId, normalised, cancellationToken);
        if (duplicate is not null && duplicate.Id != question.Id)
            throw new DuplicateQuestionException();

        question.Revise(text);
        await TryDraftAsync(question, cancellationToken);
        await _questions.SaveAsync(cancellationToken);
        return QuestionView.From(question, includeDraft: false);
    }

    public async Task<IReadOnlyList<QuestionView>> ListAsync(Guid actorId, UserRole actorRole, Guid cohortId, string? status, CancellationToken cancellationToken)
    {
        await _cohorts.RequireVisibleCohort(actorId, actorRole, cohortId, cancellationToken);
        var parsed = ParseStatus(status);
        var questions = await _questions.ListAsync(cohortId, parsed, cancellationToken);
        if (actorRole == UserRole.Mentee)
            questions = questions.Where(question => question.MenteeId == actorId).ToList();

        var includeDraft = actorRole is UserRole.Mentor or UserRole.Admin;
        return questions.Select(question => QuestionView.From(question, includeDraft || question.Verdict is not null)).ToList();
    }

    public async Task<QuestionView> GetAsync(Guid actorId, UserRole actorRole, Guid questionId, CancellationToken cancellationToken)
    {
        var question = await RequireQuestion(questionId, cancellationToken);
        await _cohorts.RequireVisibleCohort(actorId, actorRole, question.CohortId, cancellationToken);
        if (actorRole == UserRole.Mentee && question.MenteeId != actorId)
            throw new ForbiddenException("You can open only your own questions.");

        var includeDraft = actorRole is UserRole.Mentor or UserRole.Admin || question.Verdict is not null;
        return QuestionView.From(question, includeDraft);
    }

    public async Task<QuestionView> GenerateDraftAsync(Guid actorId, UserRole actorRole, Guid questionId, CancellationToken cancellationToken)
    {
        var question = await RequireQuestion(questionId, cancellationToken);
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, question.CohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an assigned mentor can retry a draft.");

        await TryDraftAsync(question, cancellationToken);
        await _questions.SaveAsync(cancellationToken);
        return QuestionView.From(question, includeDraft: true);
    }

    public async Task<QuestionView> VerdictAsync(Guid actorId, UserRole actorRole, Guid questionId, string type, string? correction, string? remark, string? shortAnswer, CancellationToken cancellationToken)
    {
        var question = await RequireQuestion(questionId, cancellationToken);
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, question.CohortId, cancellationToken);
        if (!cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an assigned mentor can give a verdict.");

        ApplyVerdict(question, actorId, type, correction, remark, shortAnswer);
        await _questions.SaveAsync(cancellationToken);
        await _activity.AuditAsync(actorId, "VerdictPosted", question.Id.ToString(), cancellationToken);
        var notice = type.Trim().Equals("OUT_OF_SCOPE", StringComparison.OrdinalIgnoreCase)
            ? "Your mentor marked the question out of scope."
            : "Your mentor posted a verdict.";
        await _activity.NotifyAsync(question.MenteeId, "VerdictPosted", notice, cancellationToken);
        return QuestionView.From(question, includeDraft: true);
    }

    private void ApplyVerdict(Question question, Guid mentorId, string type, string? correction, string? remark, string? shortAnswer)
    {
        var now = _clock.UtcNow;
        switch (type.Trim().ToUpperInvariant())
        {
            case "AGREE":
                question.Agree(mentorId, remark, now);
                break;
            case "WRONG":
                question.MarkWrong(mentorId, correction ?? string.Empty, now);
                break;
            case "OUT_OF_SCOPE":
                question.MarkOutOfScope(mentorId, remark, shortAnswer, now);
                break;
            default:
                throw new InvalidRequestException("Verdict must be AGREE, WRONG, or OUT_OF_SCOPE.");
        }
    }

    private async Task TryDraftAsync(Question question, CancellationToken cancellationToken)
    {
        var notes = await _notes.ListForCohortAsync(question.CohortId, cancellationToken);
        var published = notes.Where(note => note.IsInAiPack()).Select(note => note.Title + ": " + note.Body).ToList();
        DraftResult result;
        try
        {
            result = await _drafts.DraftAsync(new DraftRequest(question.Text, published), cancellationToken);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            result = new DraftResult(false, null, "unavailable");
        }

        if (result.Succeeded && !string.IsNullOrWhiteSpace(result.Body))
        {
            question.RecordDraft(result.Body, result.Model, _clock.UtcNow);
            await _activity.AuditAsync(question.MenteeId, "DraftGenerated", question.Id.ToString(), cancellationToken);
            await _activity.NotifyAsync(question.MenteeId, "DraftReady", "A draft is ready. It is not the official answer until the mentor decides.", cancellationToken);
        }
        else if (question.Status == QuestionStatus.WaitingForDraft)
            question.ContinueWithoutDraft();
    }

    private async Task<Question> RequireQuestion(Guid questionId, CancellationToken cancellationToken)
    {
        return await _questions.FindAsync(questionId, cancellationToken)
            ?? throw new NotFoundException("Question was not found.");
    }

    private static QuestionStatus? ParseStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return null;

        return status.Trim().ToUpperInvariant() switch
        {
            "WAITING_FOR_DRAFT" => QuestionStatus.WaitingForDraft,
            "NEEDS_VERDICT" => QuestionStatus.NeedsVerdict,
            "AGREED" => QuestionStatus.Agreed,
            "WRONG" => QuestionStatus.Wrong,
            "OUT_OF_SCOPE" => QuestionStatus.OutOfScope,
            _ => throw new InvalidRequestException("Unknown question status.")
        };
    }
}
