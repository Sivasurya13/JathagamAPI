using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class BirthDetailConfiguration : IEntityTypeConfiguration<BirthDetail>
{
    public void Configure(EntityTypeBuilder<BirthDetail> builder)
    {
        builder.ToTable("birth_details");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name).IsRequired().HasMaxLength(200);
        builder.Property(b => b.Gender).IsRequired();
        builder.Property(b => b.DateOfBirth).IsRequired();
        builder.Property(b => b.TimeOfBirth).IsRequired();
        builder.Property(b => b.IsUnknownTime).IsRequired().HasDefaultValue(false);
        builder.Property(b => b.BirthplaceName).IsRequired().HasMaxLength(300);
        builder.Property(b => b.Latitude).IsRequired().HasPrecision(10, 7);
        builder.Property(b => b.Longitude).IsRequired().HasPrecision(10, 7);
        builder.Property(b => b.TimezoneId).IsRequired().HasMaxLength(100);
        builder.Property(b => b.CountryCode).HasMaxLength(10);
        builder.Property(b => b.State).HasMaxLength(200);
        builder.Property(b => b.City).HasMaxLength(200);
        builder.Property(b => b.ChartStyle).IsRequired();
        builder.Property(b => b.LanguagePreference).IsRequired();
        builder.Property(b => b.Ayanamsa).IsRequired();

        builder.HasMany(b => b.ChartResults)
            .WithOne(c => c.BirthDetail)
            .HasForeignKey(c => c.BirthDetailId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
