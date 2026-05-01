using Jathagam.Application.Common;
using Jathagam.Application.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Admin;

public record DashboardStatsDto(
    int TotalCharts,
    int TotalUsers,
    int TotalSavedJathagams,
    int TotalTranslations,
    int TodayCharts,
    IReadOnlyList<DailyCountDto> Last7Days
);
public record DailyCountDto(string Date, int Count);
public record AuditLogDto(Guid Id, string? UserEmail, string Action, string EntityType, string EntityId, string? IpAddress, DateTime CreatedAt);

public class AdminDashboardHandler(IApplicationDbContext db)
{
    public async Task<ApiResponse<DashboardStatsDto>> GetStatsAsync(CancellationToken ct)
    {
        var today = DateTime.UtcNow.Date;
        var sevenDaysAgo = today.AddDays(-6);

        var totalCharts        = await db.ChartResults.CountAsync(ct);
        var totalUsers         = await db.Users.CountAsync(ct);
        var totalSaved         = await db.SavedJathagams.CountAsync(ct);
        var totalTranslations  = await db.TranslationLabels.CountAsync(ct);
        var todayStart         = today;
        var tomorrowStart      = today.AddDays(1);
        var todayCharts        = await db.ChartResults.CountAsync(c => c.CalculatedAt >= todayStart && c.CalculatedAt < tomorrowStart, ct);

        // Charts per day for last 7 days — pull raw data and group client-side
        // to avoid EF Core translation issues with .Date on DateTime
        var last7Raw = await db.ChartResults
            .Where(c => c.CalculatedAt >= sevenDaysAgo)
            .Select(c => c.CalculatedAt)
            .ToListAsync(ct);

        var last7RawData = last7Raw
            .GroupBy(d => d.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .OrderBy(x => x.Date)
            .ToList();

        // Fill in missing days
        var last7 = Enumerable.Range(0, 7)
            .Select(i => today.AddDays(-6 + i))
            .Select(d => new DailyCountDto(
                d.ToString("yyyy-MM-dd"),
                last7RawData.FirstOrDefault(x => x.Date == d)?.Count ?? 0))
            .ToList();

        return ApiResponse<DashboardStatsDto>.Ok(new DashboardStatsDto(
            totalCharts, totalUsers, totalSaved, totalTranslations, todayCharts, last7));
    }

    public async Task<ApiResponse<IReadOnlyList<AuditLogDto>>> GetAuditLogsAsync(
        int page, int pageSize, CancellationToken ct)
    {
        var skip = (page - 1) * pageSize;

        var rawLogs = await db.AdminAuditLogs
            .OrderByDescending(l => l.CreatedAt)
            .Skip(skip).Take(pageSize)
            .ToListAsync(ct);

        var userIds = rawLogs.Where(l => l.UserId.HasValue).Select(l => l.UserId!.Value).Distinct().ToList();
        var usersMap = await db.Users
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Email, ct);

        var logs = rawLogs.Select(l => new AuditLogDto(
            l.Id,
            l.UserId.HasValue && usersMap.TryGetValue(l.UserId.Value, out var email) ? email : null,
            l.Action, l.EntityType, l.EntityId, l.IpAddress, l.CreatedAt))
            .ToList();

        return ApiResponse<IReadOnlyList<AuditLogDto>>.Ok(logs);
    }
}
