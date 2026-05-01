using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Jathagam.Persistence.Configurations;

public class YogaResultConfiguration : IEntityTypeConfiguration<YogaResult>
{
    public void Configure(EntityTypeBuilder<YogaResult> builder)
    {
        builder.ToTable("yoga_results");
        builder.HasKey(y => y.Id);
        builder.Property(y => y.YogaName).IsRequired().HasMaxLength(200);
        builder.Property(y => y.DescriptionKey).HasMaxLength(300);
        builder.HasIndex(y => y.ChartResultId);
    }
}

public class DoshaResultConfiguration : IEntityTypeConfiguration<DoshaResult>
{
    public void Configure(EntityTypeBuilder<DoshaResult> builder)
    {
        builder.ToTable("dosha_results");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.DoshaName).IsRequired().HasMaxLength(200);
        builder.Property(d => d.DescriptionKey).HasMaxLength(300);
        builder.HasIndex(d => d.ChartResultId);
    }
}

public class PredictionRuleConfiguration : IEntityTypeConfiguration<PredictionRule>
{
    public void Configure(EntityTypeBuilder<PredictionRule> builder)
    {
        builder.ToTable("prediction_rules");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.RuleKey).IsRequired().HasMaxLength(300);
        builder.Property(p => p.Category).IsRequired().HasMaxLength(100);
        builder.Property(p => p.ConditionJson).IsRequired();
        builder.Property(p => p.OutputKey).IsRequired().HasMaxLength(300);
        builder.HasIndex(p => new { p.Category, p.IsActive });
        builder.HasIndex(p => p.RuleKey).IsUnique();
    }
}

public class RemedyConfiguration : IEntityTypeConfiguration<Remedy>
{
    public void Configure(EntityTypeBuilder<Remedy> builder)
    {
        builder.ToTable("remedies");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.DoshaName).IsRequired().HasMaxLength(200);
        builder.Property(r => r.RemedyType).IsRequired().HasMaxLength(100);
        builder.Property(r => r.DescriptionKey).IsRequired().HasMaxLength(300);
        builder.HasIndex(r => new { r.DoshaName, r.IsActive });
    }
}

public class FaqItemConfiguration : IEntityTypeConfiguration<FaqItem>
{
    public void Configure(EntityTypeBuilder<FaqItem> builder)
    {
        builder.ToTable("faq_items");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.QuestionKey).IsRequired().HasMaxLength(300);
        builder.Property(f => f.AnswerKey).IsRequired().HasMaxLength(300);
    }
}

public class SeoPageConfiguration : IEntityTypeConfiguration<SeoPage>
{
    public void Configure(EntityTypeBuilder<SeoPage> builder)
    {
        builder.ToTable("seo_pages");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Slug).IsRequired().HasMaxLength(300);
        builder.Property(s => s.TitleKey).IsRequired().HasMaxLength(300);
        builder.Property(s => s.MetaDescriptionKey).HasMaxLength(300);
        builder.Property(s => s.ContentJson).IsRequired();
        builder.HasIndex(s => s.Slug).IsUnique();
    }
}

public class ReportSectionConfigConfiguration : IEntityTypeConfiguration<ReportSectionConfig>
{
    public void Configure(EntityTypeBuilder<ReportSectionConfig> builder)
    {
        builder.ToTable("report_section_configs");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.SectionKey).IsRequired().HasMaxLength(200);
        builder.Property(r => r.LabelKey).HasMaxLength(300);
        builder.HasIndex(r => r.SectionKey).IsUnique();
    }
}

public class AdminAuditLogConfiguration : IEntityTypeConfiguration<AdminAuditLog>
{
    public void Configure(EntityTypeBuilder<AdminAuditLog> builder)
    {
        builder.ToTable("admin_audit_logs");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Action).IsRequired().HasMaxLength(200);
        builder.Property(a => a.EntityType).IsRequired().HasMaxLength(200);
        builder.Property(a => a.EntityId).HasMaxLength(200);
        builder.Property(a => a.IpAddress).HasMaxLength(50);
        builder.HasIndex(a => new { a.UserId, a.CreatedAt });
        builder.HasIndex(a => a.EntityType);
    }
}
