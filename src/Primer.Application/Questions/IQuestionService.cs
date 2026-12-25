using Primer.Domain.Users;

namespace Primer.Application.Questions;

public interface IQuestionService
{
    Task<QuestionView> AskAsync(Guid actorId, UserRole actorRole, Guid cohortId, string text, CancellationToken cancellationToken);
    Task<QuestionView> ReviseAsync(Guid actorId, Guid questionId, string text, CancellationToken cancellationToken);
    Task<IReadOnlyList<QuestionView>> ListAsync(Guid actorId, UserRole actorRole, Guid cohortId, string? status, CancellationToken cancellationToken);
    Task<QuestionView> GetAsync(Guid actorId, UserRole actorRole, Guid questionId, CancellationToken cancellationToken);
    Task<QuestionView> GenerateDraftAsync(Guid actorId, UserRole actorRole, Guid questionId, CancellationToken cancellationToken);
    Task<QuestionView> VerdictAsync(Guid actorId, UserRole actorRole, Guid questionId, string type, string? correction, string? remark, string? shortAnswer, CancellationToken cancellationToken);
    Task<int> AiWrongCountAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
    Task<CohortReport> ReportAsync(Guid actorId, UserRole actorRole, Guid cohortId, CancellationToken cancellationToken);
}
