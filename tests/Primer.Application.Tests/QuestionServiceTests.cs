using Primer.Application.Activity;
using Primer.Application.Cohorts;
using Primer.Application.Common;
using Primer.Application.Drafts;
using Primer.Application.Notes;
using Primer.Application.Questions;
using Primer.Domain.Cohorts;
using Primer.Domain.Notes;
using Primer.Domain.Questions;
using Primer.Domain.Users;

namespace Primer.Application.Tests;

public sealed class QuestionServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 22, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task Asking_hides_the_draft_from_the_mentee()
    {
        var world = OpenWorld();

        var asked = await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        Assert.Equal("NEEDS_VERDICT", asked.Status);
        Assert.Null(asked.Draft);
    }

    [Fact]
    public async Task A_mentor_can_see_the_draft_before_the_verdict()
    {
        var world = OpenWorld();
        var asked = await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        var seen = await world.Questions.GetAsync(world.MentorId, UserRole.Mentor, asked.Id, CancellationToken.None);

        Assert.Equal("404 means not found.", seen.Draft);
    }

    [Fact]
    public async Task A_duplicate_question_in_the_same_cohort_is_rejected()
    {
        var world = OpenWorld();
        await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        await Assert.ThrowsAsync<DuplicateQuestionException>(() =>
            world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "  what   does http 404 mean? ", CancellationToken.None));
    }

    [Fact]
    public async Task A_mentee_cannot_open_another_mentees_question()
    {
        var world = OpenWorld();
        var otherMentee = Guid.NewGuid();
        world.Cohort.AddMember(otherMentee, MembershipRole.Mentee, Now);
        var asked = await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        await Assert.ThrowsAsync<ForbiddenException>(() =>
            world.Questions.GetAsync(otherMentee, UserRole.Mentee, asked.Id, CancellationToken.None));
    }

    [Fact]
    public async Task A_failed_draft_still_reaches_the_mentor_queue()
    {
        var world = OpenWorld(new FailedDrafts());

        var asked = await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        Assert.Equal("NEEDS_VERDICT", asked.Status);
        Assert.Null(asked.Draft);
    }

    [Fact]
    public async Task Agree_makes_the_draft_visible_to_the_mentee()
    {
        var world = OpenWorld();
        var asked = await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        await world.Questions.VerdictAsync(world.MentorId, UserRole.Mentor, asked.Id, "AGREE", null, null, null, CancellationToken.None);
        var seen = await world.Questions.GetAsync(world.MenteeId, UserRole.Mentee, asked.Id, CancellationToken.None);

        Assert.Equal("AGREED", seen.Status);
        Assert.Equal("404 means not found.", seen.Draft);
        Assert.Equal("AGREE", seen.Verdict);
    }

    [Fact]
    public async Task Out_of_scope_uses_the_spaced_api_name()
    {
        var world = OpenWorld();
        var asked = await world.Questions.AskAsync(world.MenteeId, UserRole.Mentee, world.Cohort.Id, "What does HTTP 404 mean?", CancellationToken.None);

        var judged = await world.Questions.VerdictAsync(world.MentorId, UserRole.Mentor, asked.Id, "OUT_OF_SCOPE", null, null, null, CancellationToken.None);

        Assert.Equal("OUT_OF_SCOPE", judged.Status);
        Assert.Equal("OUT_OF_SCOPE", judged.Verdict);
    }

    private static TestWorld OpenWorld(IAiDraftSource? drafts = null)
    {
        var mentorId = Guid.NewGuid();
        var menteeId = Guid.NewGuid();
        var cohort = Cohort.Create("Foundation", "HTTP notes", new DateOnly(2026, 12, 1), new DateOnly(2027, 3, 1), Now);
        cohort.AddMember(mentorId, MembershipRole.Mentor, Now);
        cohort.AddMember(menteeId, MembershipRole.Mentee, Now);
        cohort.Open();

        var note = Note.Create(cohort.Id, mentorId, "HTTP", "404 means not found.", Now);
        note.Publish();

        var questions = new FakeQuestions();
        var service = new QuestionService(
            questions,
            new FakeNotes(note),
            new FakeCohorts(cohort),
            drafts ?? new FixedDrafts(),
            new FakeActivity(),
            new FixedClock());

        return new TestWorld(service, cohort, mentorId, menteeId);
    }

    private sealed record TestWorld(QuestionService Questions, Cohort Cohort, Guid MentorId, Guid MenteeId);

    private sealed class FakeCohorts : ICohortService
    {
        private readonly Cohort _cohort;

        public FakeCohorts(Cohort cohort) => _cohort = cohort;

        public Task<Cohort> RequireVisibleCohort(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
        {
            if (cohortId != _cohort.Id)
                throw new NotFoundException("Cohort was not found.");
            if (actorRole != UserRole.Admin && !_cohort.HasActiveMember(actorId))
                throw new ForbiddenException("You can see only cohorts you belong to.");
            return Task.FromResult(_cohort);
        }

        public Task<CohortView> CreateAsync(Guid actorId, UserRole actorRole, string name, string description, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<CohortView> UpdateAsync(UserRole actorRole, Guid cohortId, string name, string description, DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task AddMemberAsync(UserRole actorRole, Guid cohortId, Guid userId, string membershipRole, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task RemoveMemberAsync(UserRole actorRole, Guid cohortId, Guid userId, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task OpenAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task CloseAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task ArchiveAsync(UserRole actorRole, Guid cohortId, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<IReadOnlyList<CohortView>> ListAsync(Guid actorId, UserRole actorRole, CancellationToken cancellationToken) => throw new NotImplementedException();
        public Task<CohortView> GetAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken) => throw new NotImplementedException();
    }

    private sealed class FakeQuestions : IQuestionRepository
    {
        private readonly List<Question> _items = [];

        public Task<Question?> FindAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(_items.FirstOrDefault(question => question.Id == id));

        public Task<Question?> FindByNormalisedTextAsync(Guid cohortId, string normalisedText, CancellationToken cancellationToken)
            => Task.FromResult(_items.FirstOrDefault(question => question.CohortId == cohortId && question.NormalisedText == normalisedText));

        public Task<IReadOnlyList<Question>> ListAsync(Guid cohortId, QuestionStatus? status, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<Question>>(_items.Where(question => question.CohortId == cohortId && (status is null || question.Status == status)).ToList());

        public Task AddAsync(Question question, CancellationToken cancellationToken)
        {
            _items.Add(question);
            return Task.CompletedTask;
        }

        public Task SaveAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        public Task<int> CountWrongAsync(Guid cohortId, CancellationToken cancellationToken)
            => Task.FromResult(_items.Count(question => question.CohortId == cohortId && question.Status == QuestionStatus.Wrong));

        public Task<int> CountByStatusAsync(Guid cohortId, QuestionStatus status, CancellationToken cancellationToken)
            => Task.FromResult(_items.Count(question => question.CohortId == cohortId && question.Status == status));

        public Task<IReadOnlyList<MentorVerdictCount>> CountVerdictsByMentorAsync(Guid cohortId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<MentorVerdictCount>>([]);
    }

    private sealed class FakeNotes : INoteRepository
    {
        private readonly Note _note;

        public FakeNotes(Note note) => _note = note;

        public Task<Note?> FindAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(id == _note.Id ? _note : null);

        public Task<IReadOnlyList<Note>> ListForCohortAsync(Guid cohortId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyList<Note>>(cohortId == _note.CohortId ? [_note] : []);

        public Task AddAsync(Note note, CancellationToken cancellationToken) => Task.CompletedTask;

        public Task SaveAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }

    private sealed class FixedDrafts : IAiDraftSource
    {
        public Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
            => Task.FromResult(new DraftResult(true, "404 means not found.", "test-model"));
    }

    private sealed class FailedDrafts : IAiDraftSource
    {
        public Task<DraftResult> DraftAsync(DraftRequest request, CancellationToken cancellationToken)
            => Task.FromResult(new DraftResult(false, null, "unavailable"));
    }

    private sealed class FakeActivity : IActivityLog
    {
        public Task AuditAsync(Guid userId, string action, string entity, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task NotifyAsync(Guid userId, string type, string text, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task<IReadOnlyList<NotificationView>> ListAsync(Guid userId, CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<NotificationView>>([]);
        public Task<IReadOnlyList<AuditView>> ListAuditAsync(CancellationToken cancellationToken) => Task.FromResult<IReadOnlyList<AuditView>>([]);
    }

    private sealed class FixedClock : IClock
    {
        public DateTimeOffset UtcNow => Now;
    }
}
