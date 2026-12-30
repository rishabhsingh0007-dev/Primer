using Microsoft.EntityFrameworkCore;
using Primer.Domain.Audit;
using Primer.Domain.Cohorts;
using Primer.Domain.Notes;
using Primer.Domain.Notifications;
using Primer.Domain.Questions;
using Primer.Domain.Users;

namespace Primer.Infrastructure.Persistence;

public sealed class PrimerDbContext : DbContext
{
    public PrimerDbContext(DbContextOptions<PrimerDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Cohort> Cohorts => Set<Cohort>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<AiDraft> AiDrafts => Set<AiDraft>();
    public DbSet<MentorVerdict> Verdicts => Set<MentorVerdict>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PrimerDbContext).Assembly);
    }
}
