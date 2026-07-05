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
///  5. Compute sidereal Ascendant (Lagna) and its Navamsa sign.
///  6. Map each planet to Rasi, Nakshatra, Pada, Navamsa, House.
///  7. Build whole-sign house cusp list.
///  8. Calculate Panchangam (Tithi, Yoga, Karana, Vara, Sunrise, Sunset).
///  9. Calculate Vimshottari Dasha tree (9 Maha × 9 Antara).
/// 10. Detect Yogas and Doshas.
/// 11. Build Rasi and Navamsa South/North Indian chart cell grids.
/// 12. Build JanmaNakshatra summary from Moon's longitude.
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

        // 5. Sidereal Ascendant (Lagna) and its Navamsa sign
        double lagnaLon = EphemerisCalculator.CalculateAscendant(
            swe, jd, (double)input.Latitude, (double)input.Longitude, ayanamsaValue);
        Rasi lagnaRasi        = RasiMapper.GetRasi(lagnaLon);
        Rasi navamsaLagnaRasi = NavamsaCalculator.GetNavamsaRasi(lagnaLon);

        // 6. Map 9 planets to DTOs (includes SignLord + NakshatraLord)
        var ninePlanetDtos = BuildPlanetDtos(rawPlanets, lagnaRasi);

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

        // 10. Yogas and Doshas (use only the 9-planet tuples indexed by Graha enum value)
        var planetTuples = ninePlanetDtos
            .Select(p => (p.Rasi, p.House, p.IsRetrograde))
            .ToArray();

        var yogas  = YogaDetector.Detect(planetTuples, lagnaRasi);
        var doshas = DoshaDetector.Detect(planetTuples, lagnaRasi);

        // 11. Chart grids — built from 9 planets only; Lagna is shown via IsLagna cell flag
        var chartData = ChartLayoutBuilder.Build(lagnaRasi, navamsaLagnaRasi, ninePlanetDtos, input.ChartStyle);

        // 12. JanmaNakshatra from Moon's longitude
        var janmaNakshatra = BuildJanmaNakshatra(rawPlanets[(int)Graha.Moon].Longitude);

        // 13. Append Lagna as 10th row in the planets table
        var allPlanetDtos = BuildAllPlanetDtos(ninePlanetDtos, lagnaLon, lagnaRasi, navamsaLagnaRasi);

        // 14. Numerology
        var numerology = NumerologyCalculator.Calculate(input.DateOfBirth, lagnaRasi);

        // 15. Marriage suggestions
        var marriageSuggestions = MarriageSuggestionsCalculator.Calculate(
            lagnaRasi, janmaNakshatra.Nakshatra, ninePlanetDtos);

        // 16. Vastu details
        var vastuDetails = VastuDetailsCalculator.Calculate(lagnaRasi);

        // 17. Ashtakavarga (Sun + Moon)
        var ashtakavarga = AshtakavargaCalculator.Calculate(ninePlanetDtos, lagnaRasi);

        var lagnaDto = new LagnaDto(
            Rasi:        lagnaRasi,
            Longitude:   (decimal)lagnaLon,
            Lord:        VedicNames.RasiLord[lagnaRasi].ToString(),
            NavamsaRasi: navamsaLagnaRasi);

        return new ChartCalculationResultDto(
            JulianDay:           (decimal)jd,
            Ayanamsa:            input.Ayanamsa,
            AyanamsaValue:       (decimal)ayanamsaValue,
            Lagna:               lagnaDto,
            JanmaNakshatra:      janmaNakshatra,
            PlanetaryPositions:  allPlanetDtos,
            HousePositions:      houseDtos,
            ChartData:           chartData,
            Panchangam:          panchangam,
            MahaDashas:          dashas,
            Yogas:               yogas,
            Doshas:              doshas,
            Numerology:          numerology,
            MarriageSuggestions: marriageSuggestions,
            VastuDetails:        vastuDetails,
            Ashtakavarga:        ashtakavarga);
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

            Rasi rasi             = RasiMapper.GetRasi(lon);
            decimal degInRasi     = (decimal)RasiMapper.GetDegreeInRasi(lon);
            var (nakshatra, pada) = NakshatraMapper.GetNakshatraPada(lon);
            Rasi navamsa          = NavamsaCalculator.GetNavamsaRasi(lon);
            int house             = HouseCalculator.GetHouseNumber(rasi, lagnaRasi);
            int nakLordIdx        = DashaConstants.GetDashaLordIndex((int)nakshatra);

            list.Add(new PlanetPositionDto(
                Graha:          graha,
                Rasi:           rasi,
                Longitude:      (decimal)lon,
                DegreeInRasi:   degInRasi,
                Nakshatra:      nakshatra,
                Pada:           pada,
                House:          house,
                IsRetrograde:   rawPlanets[i].IsRetrograde,
                SpeedPerDay:    (decimal)rawPlanets[i].Speed,
                NavamsaRasi:    navamsa,
                NakshatraTamil: VedicNames.NakshatraTamilNames[nakshatra],
                PadaTamilLabel: VedicNames.PadaTamilLabels[pada],
                SignLord:       VedicNames.RasiLord[rasi].ToString(),
                NakshatraLord:  DashaConstants.DashaSequence[nakLordIdx].ToString()
            ));
        }

        return list;
    }

    /// <summary>
    /// Appends the Lagna (Ascendant) as a 10th virtual planet row for the planets display table.
    /// Lagna is excluded from Yoga/Dosha detection and chart layout so this is done last.
    /// </summary>
    private static IReadOnlyList<PlanetPositionDto> BuildAllPlanetDtos(
        IReadOnlyList<PlanetPositionDto> ninePlanets,
        double lagnaLon,
        Rasi lagnaRasi,
        Rasi navamsaLagnaRasi)
    {
        var all = new List<PlanetPositionDto>(ninePlanets);

        var (lagnaNak, lagnaPada) = NakshatraMapper.GetNakshatraPada(lagnaLon);
        int lagnaLordIdx          = DashaConstants.GetDashaLordIndex((int)lagnaNak);

        all.Add(new PlanetPositionDto(
            Graha:          Graha.Lagna,
            Rasi:           lagnaRasi,
            Longitude:      (decimal)lagnaLon,
            DegreeInRasi:   (decimal)(lagnaLon % 30.0),
            Nakshatra:      lagnaNak,
            Pada:           lagnaPada,
            House:          1,
            IsRetrograde:   false,
            SpeedPerDay:    0m,
            NavamsaRasi:    navamsaLagnaRasi,
            NakshatraTamil: VedicNames.NakshatraTamilNames[lagnaNak],
            PadaTamilLabel: VedicNames.PadaTamilLabels[lagnaPada],
            SignLord:       VedicNames.RasiLord[lagnaRasi].ToString(),
            NakshatraLord:  DashaConstants.DashaSequence[lagnaLordIdx].ToString()
        ));

        return all;
    }

    /// <summary>
    /// Builds the Janma Nakshatra summary from the Moon's sidereal longitude.
    /// NakshatraLord is derived from the Vimshottari dasha sequence:
    ///   lordIndex = (nakshatraIndex − 1) % 9
    /// </summary>
    private static JanmaNakshatraDto BuildJanmaNakshatra(double moonLongitude)
    {
        var (nakshatra, pada) = NakshatraMapper.GetNakshatraPada(moonLongitude);
        int lordIdx           = DashaConstants.GetDashaLordIndex((int)nakshatra);
        string lord           = DashaConstants.DashaSequence[lordIdx].ToString();

        return new JanmaNakshatraDto(
            Nakshatra:      nakshatra,
            NakshatraTamil: VedicNames.NakshatraTamilNames[nakshatra],
            NakshatraEnglish: nakshatra.ToString(),
            Pada:           pada,
            PadaTamilLabel: VedicNames.PadaTamilLabels[pada],
            MoonLongitude:  (decimal)moonLongitude,
            NakshatraLord:  lord);
    }
}
