using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class SavedJathagamConfiguration : IEntityTypeConfiguration<SavedJathagam>
{
    public void Configure(EntityTypeBuilder<SavedJathagam> builder)
    {
        builder.ToTable("saved_jathagams");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Title).IsRequired().HasMaxLength(300);
        builder.Property(s => s.ShareToken).HasMaxLength(100);

        builder.HasIndex(s => s.ShareToken).IsUnique().HasFilter("share_token IS NOT NULL");
        builder.HasIndex(s => s.UserId).HasFilter("user_id IS NOT NULL");
        builder.HasQueryFilter(s => s.DeletedAt == null);

        builder.HasOne(s => s.BirthDetail)
            .WithMany(b => b.SavedJathagams)
            .HasForeignKey(s => s.BirthDetailId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.ChartResult)
            .WithMany(c => c.SavedJathagams)
            .HasForeignKey(s => s.ChartResultId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
