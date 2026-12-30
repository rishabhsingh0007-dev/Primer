using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Primer.Domain.Questions;

namespace Primer.Infrastructure.Persistence.Configurations;

public sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("questions");
        builder.HasKey(question => question.Id);
        builder.Property(question => question.Id).ValueGeneratedNever();
        builder.Property(question => question.Text).IsRequired();
        builder.Property(question => question.NormalisedText).HasMaxLength(2000).IsRequired();
        builder.Property(question => question.Status).HasConversion<string>().HasMaxLength(30);
        builder.HasIndex(question => new { question.CohortId, question.NormalisedText }).IsUnique();
        builder.Navigation(question => question.Drafts)
            .HasField("_drafts")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(question => question.Drafts)
            .WithOne()
            .HasForeignKey(draft => draft.QuestionId);
        builder.HasOne(question => question.Verdict)
            .WithOne()
            .HasForeignKey<MentorVerdict>(verdict => verdict.QuestionId);
    }
}
