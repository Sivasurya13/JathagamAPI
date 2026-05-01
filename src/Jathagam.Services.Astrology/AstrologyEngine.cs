using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;
using Jathagam.Services.Astrology.Core;
using Jathagam.Services.Astrology.Utilities;
using SwissEphNet;

namespace Jathagam.Services.Astrology;

/// <summary>
/// Production-grade Vedic astrology engine backed by SwissEphNet.
///
/// Processing pipeline for each request:
///  1. Convert local birth date/time → UTC via NodaTime (handles DST, historical TZ).
///  2. Compute Julian Day (UT) from UTC.
///  3. Set Lahiri/Raman/KP sidereal mode; retrieve ayanamsa value.
///  4. Calculate tropical planetary longitudes → apply ayanamsa → sidereal.
///  5. Compute sidereal Ascendant (Lagna).
///  6. Map each planet to Rasi, Nakshatra, Pada, Navamsa, House.
///  7. Build whole-sign house cusp list.
///  8. Calculate Panchangam (Tithi, Yoga, Karana, Vara, Sunrise, Sunset).
///  9. Calculate Vimshottari Dasha tree (9 Maha × 9 Antara).
/// 10. Detect Yogas and Doshas.
/// 11. Build South- / North-Indian chart cell grid.
/// </summary>
public sealed class AstrologyEngine : IAstrologyEngine
{
    public async Task<ChartCalculationResultDto> CalculateAsync(
        BirthInputDto input, CancellationToken ct = default)
    {
        // Run blocking CPU work on the thread pool so ASP.NET request thread is free
        return await Task.Run(() => Calculate(input), ct);
    }

    private static ChartCalculationResultDto Calculate(BirthInputDto input)
    {
        using var swe = new SwissEph();

        // 1. Convert birth time to UTC
        var utcBirth = TimeZoneConverter.ToUtc(input.DateOfBirth, input.TimeOfBirth, input.TimezoneId);

        // 2. Julian Day (UT) for birth moment
        double jd = EphemerisCalculator.ToJulianDay(swe, utcBirth);

        // 3. Sidereal mode + ayanamsa
        double ayanamsaValue = EphemerisCalculator.SetSiderealMode(swe, input.Ayanamsa, jd);

        // 4. Planet sidereal longitudes
        var rawPlanets = EphemerisCalculator.CalculatePlanets(swe, jd);

        // 5. Sidereal Ascendant (Lagna)
        double lagnaLon = EphemerisCalculator.CalculateAscendant(
            swe, jd, (double)input.Latitude, (double)input.Longitude, ayanamsaValue);
        Rasi lagnaRasi = RasiMapper.GetRasi(lagnaLon);

        // 6. Map planets to DTOs
        var planetDtos = BuildPlanetDtos(rawPlanets, lagnaRasi);

        // 7. House cusp list
        var houseDtos = HouseCalculator.BuildHousePositions(lagnaRasi);

        // 8. Panchangam
        var utcMidnight = TimeZoneConverter.MidnightToUtc(input.DateOfBirth, input.TimezoneId);
        double midnightJd = EphemerisCalculator.ToJulianDay(swe, utcMidnight);

        var panchangam = PanchangamCalculator.Calculate(
            swe, jd,
            rawPlanets[(int)Graha.Sun].Longitude,
            rawPlanets[(int)Graha.Moon].Longitude,
            (double)input.Latitude,
            (double)input.Longitude,
            midnightJd);

        // 9. Vimshottari Dasha
        var dashas = DashaCalculator.Calculate(input.DateOfBirth, rawPlanets[(int)Graha.Moon].Longitude);

        // 10. Yogas and Doshas — use (Rasi, House, IsRetrograde) tuples
        var planetTuples = planetDtos
            .Select(p => (p.Rasi, p.House, p.IsRetrograde))
            .ToArray();

        var yogas  = YogaDetector.Detect(planetTuples, lagnaRasi);
        var doshas = DoshaDetector.Detect(planetTuples, lagnaRasi);

        // 11. Chart grid
        var chartData = ChartLayoutBuilder.Build(lagnaRasi, planetDtos, input.ChartStyle);

        // Lagna DTO
        var lagnaDto = new LagnaDto(
            lagnaRasi,
            (decimal)lagnaLon,
            VedicNames.RasiLord[lagnaRasi].ToString());

        return new ChartCalculationResultDto(
            JulianDay: (decimal)jd,
            Ayanamsa: input.Ayanamsa,
            AyanamsaValue: (decimal)ayanamsaValue,
            Lagna: lagnaDto,
            PlanetaryPositions: planetDtos,
            HousePositions: houseDtos,
            ChartData: chartData,
            Panchangam: panchangam,
            MahaDashas: dashas,
            Yogas: yogas,
            Doshas: doshas);
    }

    private static IReadOnlyList<PlanetPositionDto> BuildPlanetDtos(
        (double Longitude, double Speed, bool IsRetrograde)[] rawPlanets,
        Rasi lagnaRasi)
    {
        var list = new List<PlanetPositionDto>(9);

        for (int i = 0; i < 9; i++)
        {
            var graha = (Graha)i;
            double lon = rawPlanets[i].Longitude;

            Rasi rasi         = RasiMapper.GetRasi(lon);
            decimal degInRasi = (decimal)RasiMapper.GetDegreeInRasi(lon);
            var (nakshatra, pada) = NakshatraMapper.GetNakshatraPada(lon);
            Rasi navamsa      = NavamsaCalculator.GetNavamsaRasi(lon);
            int house         = HouseCalculator.GetHouseNumber(rasi, lagnaRasi);

            list.Add(new PlanetPositionDto(
                Graha:        graha,
                Rasi:         rasi,
                Longitude:    (decimal)lon,
                DegreeInRasi: degInRasi,
                Nakshatra:    nakshatra,
                Pada:         pada,
                House:        house,
                IsRetrograde: rawPlanets[i].IsRetrograde,
                SpeedPerDay:  (decimal)rawPlanets[i].Speed,
                NavamsaRasi:  navamsa));
        }

        return list;
    }
}
