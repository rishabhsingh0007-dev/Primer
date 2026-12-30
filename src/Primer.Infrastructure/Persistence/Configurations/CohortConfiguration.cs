using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Primer.Domain.Cohorts;

namespace Primer.Infrastructure.Persistence.Configurations;

public sealed class CohortConfiguration : IEntityTypeConfiguration<Cohort>
{
    public void Configure(EntityTypeBuilder<Cohort> builder)
    {
        builder.ToTable("cohorts");
        builder.HasKey(cohort => cohort.Id);
        builder.Property(cohort => cohort.Id).ValueGeneratedNever();
        builder.Property(cohort => cohort.Name).HasMaxLength(200).IsRequired();
        builder.Property(cohort => cohort.Description).HasMaxLength(2000);
        builder.Property(cohort => cohort.Status).HasConversion<string>().HasMaxLength(20);
        builder.Navigation(cohort => cohort.Members)
            .HasField("_members")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasMany(cohort => cohort.Members)
            .WithOne()
            .HasForeignKey(membership => membership.CohortId);
    }
}
