using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Primer.Domain.Questions;

namespace Primer.Infrastructure.Persistence.Configurations;

public sealed class AiDraftConfiguration : IEntityTypeConfiguration<AiDraft>
{
    public void Configure(EntityTypeBuilder<AiDraft> builder)
    {
        builder.ToTable("ai_drafts");
        builder.HasKey(draft => draft.Id);
        builder.Property(draft => draft.Id).ValueGeneratedNever();
        builder.Property(draft => draft.Body).IsRequired();
        builder.Property(draft => draft.Model).HasMaxLength(100).IsRequired();
    }
}
