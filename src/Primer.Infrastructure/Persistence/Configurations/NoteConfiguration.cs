using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Primer.Domain.Notes;

namespace Primer.Infrastructure.Persistence.Configurations;

public sealed class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("notes");
        builder.HasKey(note => note.Id);
        builder.Property(note => note.Id).ValueGeneratedNever();
        builder.Property(note => note.Title).HasMaxLength(200).IsRequired();
        builder.Property(note => note.Body).IsRequired();
        builder.Property(note => note.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(note => note.CohortId);
    }
}
