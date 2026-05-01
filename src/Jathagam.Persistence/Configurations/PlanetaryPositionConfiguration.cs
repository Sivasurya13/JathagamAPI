using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class PlanetaryPositionConfiguration : IEntityTypeConfiguration<PlanetaryPosition>
{
    public void Configure(EntityTypeBuilder<PlanetaryPosition> builder)
    {
        builder.ToTable("planetary_positions");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Longitude).HasPrecision(10, 6);
        builder.Property(p => p.DegreeInRasi).HasPrecision(8, 4);
        builder.Property(p => p.SpeedPerDay).HasPrecision(8, 4);
        builder.Property(p => p.Graha).IsRequired();
        builder.Property(p => p.Rasi).IsRequired();
        builder.Property(p => p.Nakshatra).IsRequired();
        builder.Property(p => p.Pada).IsRequired();
        builder.Property(p => p.House).IsRequired();
        builder.Property(p => p.NavamsaRasi).IsRequired();

        builder.HasIndex(p => p.ChartResultId);
    }
}
