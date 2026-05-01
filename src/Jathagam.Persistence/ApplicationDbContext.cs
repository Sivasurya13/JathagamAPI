using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<BirthDetail> BirthDetails => Set<BirthDetail>();
    public DbSet<SavedJathagam> SavedJathagams => Set<SavedJathagam>();
    public DbSet<ChartResult> ChartResults => Set<ChartResult>();
    public DbSet<PlanetaryPosition> PlanetaryPositions => Set<PlanetaryPosition>();
    public DbSet<HousePosition> HousePositions => Set<HousePosition>();
    public DbSet<DashaPeriod> DashaPeriods => Set<DashaPeriod>();
    public DbSet<Panchangam> Panchangams => Set<Panchangam>();
    public DbSet<YogaResult> YogaResults => Set<YogaResult>();
    public DbSet<DoshaResult> DoshaResults => Set<DoshaResult>();
    public DbSet<TranslationLabel> TranslationLabels => Set<TranslationLabel>();
    public DbSet<PredictionRule> PredictionRules => Set<PredictionRule>();
    public DbSet<Remedy> Remedies => Set<Remedy>();
    public DbSet<FaqItem> FaqItems => Set<FaqItem>();
    public DbSet<SeoPage> SeoPages => Set<SeoPage>();
    public DbSet<ReportSectionConfig> ReportSectionConfigs => Set<ReportSectionConfig>();
    public DbSet<AdminAuditLog> AdminAuditLogs => Set<AdminAuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.Entity is Domain.Common.BaseEntity &&
                        e.State is EntityState.Added or EntityState.Modified);

        foreach (var entry in entries)
        {
            var entity = (Domain.Common.BaseEntity)entry.Entity;
            entity.UpdatedAt = DateTime.UtcNow;
            if (entry.State == EntityState.Added)
                entity.CreatedAt = DateTime.UtcNow;
        }
    }
}
