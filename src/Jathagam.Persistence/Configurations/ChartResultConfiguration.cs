using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class ChartResultConfiguration : IEntityTypeConfiguration<ChartResult>
{
    public void Configure(EntityTypeBuilder<ChartResult> builder)
    {
        builder.ToTable("chart_results");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.AyanamsaValue).HasPrecision(10, 6);
        builder.Property(c => c.JulianDay).HasPrecision(15, 6);
        builder.Property(c => c.LagnaLongitude).HasPrecision(10, 6);
        builder.Property(c => c.Ayanamsa).IsRequired();
        builder.Property(c => c.LagnaRasi).IsRequired();
        builder.Property(c => c.MoonRasi).IsRequired();
        builder.Property(c => c.SunRasi).IsRequired();
        builder.Property(c => c.CalculatedAt).IsRequired();

        builder.HasIndex(c => c.BirthDetailId);

        builder.HasMany(c => c.PlanetaryPositions)
            .WithOne(p => p.ChartResult)
            .HasForeignKey(p => p.ChartResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.HousePositions)
            .WithOne(h => h.ChartResult)
            .HasForeignKey(h => h.ChartResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.DashaPeriods)
            .WithOne(d => d.ChartResult)
            .HasForeignKey(d => d.ChartResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(c => c.Panchangam)
            .WithOne(p => p.ChartResult)
            .HasForeignKey<Panchangam>(p => p.ChartResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.YogaResults)
            .WithOne(y => y.ChartResult)
            .HasForeignKey(y => y.ChartResultId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(c => c.DoshaResults)
            .WithOne(d => d.ChartResult)
            .HasForeignKey(d => d.ChartResultId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
