using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class HousePositionConfiguration : IEntityTypeConfiguration<HousePosition>
{
    public void Configure(EntityTypeBuilder<HousePosition> builder)
    {
        builder.ToTable("house_positions");
        builder.HasKey(h => h.Id);

        builder.Property(h => h.CuspLongitude).HasPrecision(10, 6);
        builder.Property(h => h.HouseNumber).IsRequired();
        builder.Property(h => h.Rasi).IsRequired();

        builder.HasIndex(h => h.ChartResultId);
    }
}
