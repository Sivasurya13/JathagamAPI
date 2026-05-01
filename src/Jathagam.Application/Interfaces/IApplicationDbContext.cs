using Jathagam.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<BirthDetail> BirthDetails { get; }
    DbSet<SavedJathagam> SavedJathagams { get; }
    DbSet<ChartResult> ChartResults { get; }
    DbSet<PlanetaryPosition> PlanetaryPositions { get; }
    DbSet<HousePosition> HousePositions { get; }
    DbSet<DashaPeriod> DashaPeriods { get; }
    DbSet<Panchangam> Panchangams { get; }
    DbSet<YogaResult> YogaResults { get; }
    DbSet<DoshaResult> DoshaResults { get; }
    DbSet<TranslationLabel> TranslationLabels { get; }
    DbSet<PredictionRule> PredictionRules { get; }
    DbSet<Remedy> Remedies { get; }
    DbSet<FaqItem> FaqItems { get; }
    DbSet<SeoPage> SeoPages { get; }
    DbSet<ReportSectionConfig> ReportSectionConfigs { get; }
    DbSet<AdminAuditLog> AdminAuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
