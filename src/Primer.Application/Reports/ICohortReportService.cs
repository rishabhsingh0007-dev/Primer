using Primer.Domain.Users;

namespace Primer.Application.Reports;

public interface ICohortReportService
{
    Task<int> AiWrongCountAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
    Task<CohortReport> ReportAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
}

public sealed record CohortReport(
    Guid CohortId,
    int NeedsVerdictCount,
    int AiWrongCount,
    int OutOfScopeCount,
    IReadOnlyList<MentorWorkload> MentorWorkload);

public sealed record MentorWorkload(Guid MentorId, string Name, int VerdictCount);
