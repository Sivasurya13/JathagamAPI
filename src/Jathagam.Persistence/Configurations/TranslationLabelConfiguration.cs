using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class TranslationLabelConfiguration : IEntityTypeConfiguration<TranslationLabel>
{
    public void Configure(EntityTypeBuilder<TranslationLabel> builder)
    {
        builder.ToTable("translation_labels");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Key).IsRequired().HasMaxLength(300);
        builder.Property(t => t.Language).IsRequired().HasMaxLength(10);
        builder.Property(t => t.Value).IsRequired();
        builder.Property(t => t.Context).HasMaxLength(500);

        builder.HasIndex(t => new { t.Key, t.Language }).IsUnique();
        builder.HasIndex(t => t.Language);
    }
}
