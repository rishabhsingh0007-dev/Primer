using Primer.Application.Auth;
using Primer.Application.Cohorts;
using Primer.Application.Common;
using Primer.Application.Questions;
using Primer.Domain.Questions;
using Primer.Domain.Users;

namespace Primer.Application.Reports;

public sealed class CohortReportService : ICohortReportService
{
    private readonly IQuestionRepository _questions;
    private readonly ICohortService _cohorts;
    private readonly IUserRepository _users;

    public CohortReportService(IQuestionRepository questions, ICohortService cohorts, IUserRepository users)
    {
        _questions = questions;
        _cohorts = cohorts;
        _users = users;
    }

    public async Task<int> AiWrongCountAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        if (actorRole != UserRole.Admin)
            await _cohorts.RequireVisibleCohort(actorId, actorRole, cohortId, cancellationToken);

        return await _questions.CountWrongAsync(cohortId, cancellationToken);
    }

    public async Task<CohortReport> ReportAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken)
    {
        var cohort = await _cohorts.RequireVisibleCohort(actorId, actorRole, cohortId, cancellationToken);
        if (actorRole != UserRole.Admin && !cohort.HasActiveMentor(actorId))
            throw new ForbiddenException("Only an admin or an assigned mentor can read this report.");

        var workload = new List<MentorWorkload>();
        foreach (var row in await _questions.CountVerdictsByMentorAsync(cohortId, cancellationToken))
        {
            var mentor = await _users.FindByIdAsync(row.MentorId, cancellationToken);
            workload.Add(new MentorWorkload(row.MentorId, mentor?.Name ?? "Mentor", row.VerdictCount));
        }

        return new CohortReport(
            cohortId,
            await _questions.CountByStatusAsync(cohortId, QuestionStatus.NeedsVerdict, cancellationToken),
            await _questions.CountByStatusAsync(cohortId, QuestionStatus.Wrong, cancellationToken),
            await _questions.CountByStatusAsync(cohortId, QuestionStatus.OutOfScope, cancellationToken),
            workload);
    }
}
