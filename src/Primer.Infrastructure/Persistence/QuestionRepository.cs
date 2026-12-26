using Microsoft.EntityFrameworkCore;
using Npgsql;
using Primer.Application.Questions;
using Primer.Domain.Questions;

namespace Primer.Infrastructure.Persistence;

public sealed class QuestionRepository : IQuestionRepository
{
    private readonly PrimerDbContext _db;

    public QuestionRepository(PrimerDbContext db)
    {
        _db = db;
    }

    public Task<Question?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        return Query().FirstOrDefaultAsync(question => question.Id == id, cancellationToken);
    }

    public Task<Question?> FindByNormalisedTextAsync(Guid cohortId, string normalisedText, CancellationToken cancellationToken)
    {
        return _db.Questions.FirstOrDefaultAsync(
            question => question.CohortId == cohortId && question.NormalisedText == normalisedText,
            cancellationToken);
    }

    public async Task<IReadOnlyList<Question>> ListAsync(Guid cohortId, QuestionStatus? status, CancellationToken cancellationToken)
    {
        var query = Query().Where(question => question.CohortId == cohortId);
        if (status is not null)
            query = query.Where(question => question.Status == status);

        return await query.OrderBy(question => question.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Question question, CancellationToken cancellationToken)
    {
        await _db.Questions.AddAsync(question, cancellationToken);
    }

    public async Task SaveAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException postgres && postgres.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            if (postgres.ConstraintName?.Contains("NormalisedText", StringComparison.OrdinalIgnoreCase) == true)
                throw new DuplicateQuestionException();

            throw new QuestionAlreadyJudgedException();
        }
    }

    public Task<int> CountWrongAsync(Guid cohortId, CancellationToken cancellationToken)
    {
        return CountByStatusAsync(cohortId, QuestionStatus.Wrong, cancellationToken);
    }

    public Task<int> CountByStatusAsync(Guid cohortId, QuestionStatus status, CancellationToken cancellationToken)
    {
        return _db.Questions.CountAsync(
            question => question.CohortId == cohortId && question.Status == status,
            cancellationToken);
    }

    public async Task<IReadOnlyList<MentorVerdictCount>> CountVerdictsByMentorAsync(Guid cohortId, CancellationToken cancellationToken)
    {
        return await (
            from verdict in _db.Verdicts
            join question in _db.Questions on verdict.QuestionId equals question.Id
            where question.CohortId == cohortId
            group verdict by verdict.MentorId into workload
            select new MentorVerdictCount(workload.Key, workload.Count()))
            .ToListAsync(cancellationToken);
    }

    private IQueryable<Question> Query()
    {
        return _db.Questions.Include(question => question.Drafts).Include(question => question.Verdict);
    }
}
