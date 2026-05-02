using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Jathagam.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Jathagam.Application.UseCases.Jathagam;

public class GetJathagamHandler(
    IApplicationDbContext db,
    IAstrologyEngine astrologyEngine,
    IPredictionEngine predictionEngine)
{
    public async Task<ApiResponse<JathagamReportDto>> HandleByIdAsync(Guid id, Guid? userId, CancellationToken ct)
    {
        var (chartResult, forbidden) = await ResolveChartResultByAnyIdAsync(id, userId, ct);
        if (forbidden)
            return ApiResponse<JathagamReportDto>.Fail("FORBIDDEN", "Access denied.");
        if (chartResult is null)
            return ApiResponse<JathagamReportDto>.Fail("NOT_FOUND", "Jathagam not found.");

        return ApiResponse<JathagamReportDto>.Ok(await BuildReportAsync(chartResult, ct));
    }

    public async Task<ApiResponse<JathagamReportDto>> HandleByShareTokenAsync(string shareToken, CancellationToken ct)
    {
        var saved = await db.SavedJathagams
            .Include(s => s.ChartResult)
            .ThenInclude(c => c.BirthDetail)
            .FirstOrDefaultAsync(s => s.ShareToken == shareToken && s.DeletedAt == null, ct);

        if (saved is null)
            return ApiResponse<JathagamReportDto>.Fail("NOT_FOUND", "Shared Jathagam not found.");

        return ApiResponse<JathagamReportDto>.Ok(await BuildReportAsync(saved.ChartResult, ct));
    }

    /// <summary>
    /// Resolves either a SavedJathagam primary key or a ChartResult primary key to a ChartResult.
    /// </summary>
    private async Task<(ChartResult? Chart, bool Forbidden)> ResolveChartResultByAnyIdAsync(
        Guid id, Guid? userId, CancellationToken ct)
    {
        var saved = await db.SavedJathagams
            .Include(s => s.ChartResult)
            .ThenInclude(c => c.BirthDetail)
            .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null, ct);

        if (saved is not null)
        {
            if (saved.UserId.HasValue && saved.UserId != userId)
                return (null, true);

            return (saved.ChartResult, false);
        }

        var chart = await db.ChartResults
            .Include(c => c.BirthDetail)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        if (chart is null)
            return (null, false);

        var blockingSave = await db.SavedJathagams
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ChartResultId == chart.Id && s.UserId != null && s.DeletedAt == null, ct);

        if (blockingSave is not null && blockingSave.UserId != userId)
            return (null, true);

        return (chart, false);
    }

    private async Task<JathagamReportDto> BuildReportAsync(ChartResult chartResult, CancellationToken ct)
    {
        var bd = chartResult.BirthDetail;
        var input = ToBirthInput(bd);
        var chart = await astrologyEngine.CalculateAsync(input, ct);
        var lang = bd.LanguagePreference == Language.Tamil ? "ta" : "en";
        var predictions = await predictionEngine.GenerateAsync(chart, lang, ct);

        var birthSummary = new BirthSummaryDto(
            bd.Name,
            bd.Gender.ToString(),
            bd.DateOfBirth,
            bd.TimeOfBirth,
            bd.IsUnknownTime,
            bd.BirthplaceName,
            bd.TimezoneId);

        return new JathagamReportDto(
            chartResult.Id,
            birthSummary,
            chart,
            predictions,
            DateTime.UtcNow);
    }

    private static BirthInputDto ToBirthInput(BirthDetail bd) =>
        new(
            Name: bd.Name,
            Gender: bd.Gender,
            DateOfBirth: bd.DateOfBirth,
            TimeOfBirth: bd.TimeOfBirth,
            IsUnknownTime: bd.IsUnknownTime,
            BirthplaceName: bd.BirthplaceName,
            Latitude: bd.Latitude,
            Longitude: bd.Longitude,
            TimezoneId: bd.TimezoneId,
            CountryCode: bd.CountryCode,
            State: bd.State,
            City: bd.City,
            ChartStyle: bd.ChartStyle,
            Language: bd.LanguagePreference == Language.Tamil ? "ta" : "en",
            Ayanamsa: bd.Ayanamsa);
}
