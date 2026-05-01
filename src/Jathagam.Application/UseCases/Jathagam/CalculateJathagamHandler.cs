using Jathagam.Application.Common;
using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Entities;
using Jathagam.Domain.Enums;
using Mapster;

namespace Jathagam.Application.UseCases.Jathagam;

public class CalculateJathagamHandler(
    IApplicationDbContext db,
    IAstrologyEngine astrologyEngine,
    IPredictionEngine predictionEngine)
{
    public async Task<ApiResponse<JathagamReportDto>> HandleAsync(BirthInputDto input, CancellationToken ct)
    {
        // Persist birth details
        var birthDetail = new BirthDetail
        {
            Name = input.Name.Trim(),
            Gender = input.Gender,
            DateOfBirth = input.DateOfBirth,
            TimeOfBirth = input.IsUnknownTime ? new TimeOnly(12, 0) : input.TimeOfBirth,
            IsUnknownTime = input.IsUnknownTime,
            BirthplaceName = input.BirthplaceName.Trim(),
            Latitude = input.Latitude,
            Longitude = input.Longitude,
            TimezoneId = input.TimezoneId,
            CountryCode = input.CountryCode,
            State = input.State,
            City = input.City,
            ChartStyle = input.ChartStyle,
            LanguagePreference = input.Language == "ta" ? Language.Tamil : Language.English,
            Ayanamsa = input.Ayanamsa
        };

        db.BirthDetails.Add(birthDetail);

        // Delegate all calculation to the engine (implemented in Phase 3)
        var chartData = await astrologyEngine.CalculateAsync(input, ct);

        // Persist chart result
        var chartResult = new ChartResult
        {
            BirthDetailId = birthDetail.Id,
            Ayanamsa = input.Ayanamsa,
            AyanamsaValue = chartData.AyanamsaValue,
            JulianDay = chartData.JulianDay,
            LagnaLongitude = chartData.Lagna.Longitude,
            LagnaRasi = chartData.Lagna.Rasi,
            MoonRasi = chartData.PlanetaryPositions.FirstOrDefault(p => p.Graha == Graha.Moon)?.Rasi ?? Rasi.Mesha,
            SunRasi = chartData.PlanetaryPositions.FirstOrDefault(p => p.Graha == Graha.Sun)?.Rasi ?? Rasi.Mesha,
            CalculatedAt = DateTime.UtcNow
        };

        db.ChartResults.Add(chartResult);
        await db.SaveChangesAsync(ct);

        // Generate predictions (implemented in Phase 5)
        var predictions = await predictionEngine.GenerateAsync(chartData, input.Language, ct);

        var report = new JathagamReportDto(
            chartResult.Id,
            new BirthSummaryDto(
                input.Name, input.Gender.ToString(),
                input.DateOfBirth, input.TimeOfBirth,
                input.IsUnknownTime, input.BirthplaceName, input.TimezoneId),
            chartData,
            predictions,
            DateTime.UtcNow
        );

        return ApiResponse<JathagamReportDto>.Ok(report);
    }
}
