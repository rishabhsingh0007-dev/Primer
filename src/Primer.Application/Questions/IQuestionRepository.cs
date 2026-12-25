using Primer.Domain.Questions;

namespace Primer.Application.Questions;

public interface IQuestionRepository
{
    Task<Question?> FindAsync(Guid id, CancellationToken cancellationToken);
    Task<Question?> FindByNormalisedTextAsync(Guid cohortId, string normalisedText, CancellationToken cancellationToken);
    Task<IReadOnlyList<Question>> ListAsync(Guid cohortId, QuestionStatus? status, CancellationToken cancellationToken);
    Task AddAsync(Question question, CancellationToken cancellationToken);
    Task SaveAsync(CancellationToken cancellationToken);
    Task<int> CountWrongAsync(Guid cohortId, CancellationToken cancellationToken);
    Task<int> CountByStatusAsync(Guid cohortId, QuestionStatus status, CancellationToken cancellationToken);
    Task<IReadOnlyList<MentorVerdictCount>> CountVerdictsByMentorAsync(Guid cohortId, CancellationToken cancellationToken);
}

public sealed record MentorVerdictCount(Guid MentorId, int VerdictCount);
