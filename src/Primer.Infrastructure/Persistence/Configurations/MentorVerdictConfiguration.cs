using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Primer.Domain.Questions;

namespace Primer.Infrastructure.Persistence.Configurations;

public sealed class MentorVerdictConfiguration : IEntityTypeConfiguration<MentorVerdict>
{
    public void Configure(EntityTypeBuilder<MentorVerdict> builder)
    {
        builder.ToTable("verdicts");
        builder.HasKey(verdict => verdict.Id);
        builder.Property(verdict => verdict.Id).ValueGeneratedNever();
        builder.Property(verdict => verdict.Type).HasConversion<string>().HasMaxLength(20);
        builder.Property(verdict => verdict.Correction).HasMaxLength(4000);
        builder.Property(verdict => verdict.Remark).HasMaxLength(4000);
        builder.HasIndex(verdict => verdict.QuestionId).IsUnique();
    }
}
