using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class DashaPeriodConfiguration : IEntityTypeConfiguration<DashaPeriod>
{
    public void Configure(EntityTypeBuilder<DashaPeriod> builder)
    {
        builder.ToTable("dasha_periods");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Graha).IsRequired();
        builder.Property(d => d.Level).IsRequired();
        builder.Property(d => d.StartDate).IsRequired();
        builder.Property(d => d.EndDate).IsRequired();

        builder.HasIndex(d => new { d.ChartResultId, d.Level, d.StartDate });

        builder.HasOne(d => d.Parent)
            .WithMany(d => d.Children)
            .HasForeignKey(d => d.ParentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
