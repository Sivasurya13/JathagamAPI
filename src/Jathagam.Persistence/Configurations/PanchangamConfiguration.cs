using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class PanchangamConfiguration : IEntityTypeConfiguration<Panchangam>
{
    public void Configure(EntityTypeBuilder<Panchangam> builder)
    {
        builder.ToTable("panchangam");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.TithiNameKey).HasMaxLength(100);
        builder.Property(p => p.YogaNameKey).HasMaxLength(100);
        builder.Property(p => p.KaranaNameKey).HasMaxLength(100);
        builder.Property(p => p.VaraNameKey).HasMaxLength(100);
        builder.Property(p => p.SunriseUtc).IsRequired();
        builder.Property(p => p.SunsetUtc).IsRequired();

        builder.HasIndex(p => p.ChartResultId).IsUnique();
    }
}
