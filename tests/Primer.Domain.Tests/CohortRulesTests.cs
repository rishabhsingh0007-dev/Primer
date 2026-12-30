using Primer.Domain.Cohorts;
using Primer.Domain.Users;

namespace Primer.Domain.Tests;

public class CohortRulesTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 22, 8, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Public_registration_cannot_create_an_administrator()
    {
        var act = () => User.Register("Neha", "neha@test.com", "hash", UserRole.Admin, Now);

        Assert.Throws<AdminRegistrationNotAllowedException>(act);
    }

    [Fact]
    public void A_disabled_account_stays_disabled()
    {
        var user = User.Register("Neha", "neha@test.com", "hash", UserRole.Mentee, Now);

        user.Disable();

        Assert.True(user.IsDisabled);
    }

    [Fact]
    public void Email_comparison_ignores_case()
    {
        Assert.Equal(User.NormaliseEmail("Neha@test.com"), User.NormaliseEmail("neha@test.com"));
    }

    [Fact]
    public void Opening_without_a_mentor_is_rejected()
    {
        var cohort = SampleCohort();
        cohort.AddMember(Guid.NewGuid(), MembershipRole.Mentee, Now);

        var act = () => cohort.Open();

        Assert.Throws<CohortLifecycleException>(act);
    }

    [Fact]
    public void The_same_person_cannot_join_twice()
    {
        var cohort = SampleCohort();
        var userId = Guid.NewGuid();
        cohort.AddMember(userId, MembershipRole.Mentor, Now);

        var act = () => cohort.AddMember(userId, MembershipRole.Mentee, Now);

        Assert.Throws<DuplicateMembershipException>(act);
    }

    [Fact]
    public void A_closed_cohort_does_not_accept_questions()
    {
        var cohort = OpenCohort();
        cohort.Close();

        var act = () => cohort.EnsureAcceptsQuestions();

        Assert.Throws<CohortLifecycleException>(act);
    }

    [Fact]
    public void An_end_date_before_the_start_is_rejected()
    {
        var act = () => Cohort.Create(
            "DotNet",
            "Notes",
            new DateOnly(2026, 12, 20),
            new DateOnly(2026, 12, 1),
            Now);

        Assert.Throws<CohortLifecycleException>(act);
    }

    [Fact]
    public void Removing_a_member_stops_them_being_active()
    {
        var cohort = SampleCohort();
        var menteeId = Guid.NewGuid();
        cohort.AddMember(menteeId, MembershipRole.Mentee, Now);

        cohort.RemoveMember(menteeId);

        Assert.False(cohort.HasActiveMember(menteeId));
    }

    private static Cohort SampleCohort()
    {
        return Cohort.Create("DotNet", "Foundation notes", new DateOnly(2026, 12, 1), new DateOnly(2027, 3, 1), Now);
    }

    private static Cohort OpenCohort()
    {
        var cohort = SampleCohort();
        cohort.AddMember(Guid.NewGuid(), MembershipRole.Mentor, Now);
        cohort.Open();
        return cohort;
    }
}
