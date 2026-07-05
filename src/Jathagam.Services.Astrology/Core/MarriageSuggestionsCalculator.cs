using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Generates marriage-compatibility hints from the 7th house and Janma Nakshatra.
///
/// 7th house lord (Kalatra Karaka)  → lucky months and marriage direction.
/// Janma Nakshatra compatible stars → 9 compatible Nakshatras spaced at every
///   3rd position from Janma (Janma, 4th, 7th, 10th, 13th, 16th, 19th, 22nd, 25th).
/// Marriage timing hint             → based on 7th lord Dasha activation.
/// </summary>
internal static class MarriageSuggestionsCalculator
{
    internal static MarriageSuggestionsDto Calculate(
        Rasi lagnaRasi,
        Nakshatra janmaNakshatra,
        IReadOnlyList<PlanetPositionDto> ninePlanets)
    {
        // 7th house Rasi and its lord
        int seventhRasiIdx  = ((int)lagnaRasi - 1 + 6) % 12;
        Rasi seventhRasi    = (Rasi)(seventhRasiIdx + 1);
        Graha seventhLord   = VedicNames.RasiLord[seventhRasi];

        string direction      = GetDirection(seventhRasi);
        string directionTamil = VedicNames.DirectionTamil.GetValueOrDefault(direction, direction);

        string[] luckyMonths      = VedicNames.PlanetLuckyMonths.GetValueOrDefault(seventhLord, []);
        string[] luckyMonthsTamil = VedicNames.PlanetLuckyMonthsTamil.GetValueOrDefault(seventhLord, []);

        // Compatible Nakshatras: Janma, 4th, 7th … (every 3rd, 9 total)
        var compatNak      = new List<string>(9);
        var compatNakTamil = new List<string>(9);
        int janmaIdx = (int)janmaNakshatra; // 1-27

        for (int step = 0; step < 9; step++)
        {
            int idx = ((janmaIdx - 1 + step * 3) % 27) + 1;
            var nak = (Nakshatra)idx;
            compatNak.Add(nak.ToString());
            compatNakTamil.Add(VedicNames.NakshatraTamilNames.GetValueOrDefault(nak, nak.ToString()));
        }

        string timingHint = BuildTimingHint(seventhLord, lagnaRasi, ninePlanets);

        return new MarriageSuggestionsDto(
            LuckyMonths:              luckyMonths,
            LuckyMonthsTamil:         luckyMonthsTamil,
            Direction:                direction,
            DirectionTamil:           directionTamil,
            CompatibleNakshatras:     compatNak,
            CompatibleNakshatrasTamil: compatNakTamil,
            MarriageTimingHint:       timingHint,
            SeventhHouseLord:         seventhLord.ToString(),
            SeventhHouseLordTamil:    VedicNames.GrahaTamilNames.GetValueOrDefault(seventhLord, seventhLord.ToString()),
            SeventhHouseRasi:         seventhRasi.ToString(),
            SeventhHouseRasiTamil:    VedicNames.RasiTamilNames.GetValueOrDefault(seventhRasi, seventhRasi.ToString())
        );
    }

    /// <summary>
    /// 7th house element → marriage direction.
    /// Fire=South, Earth=South-West, Air=West, Water=North.
    /// </summary>
    private static string GetDirection(Rasi seventhRasi) =>
        RasiMapper.GetElement(seventhRasi) switch
        {
            RasiElement.Fire  => "South",
            RasiElement.Earth => "South-West",
            RasiElement.Air   => "West",
            RasiElement.Water => "North",
            _                 => "East"
        };

    private static string BuildTimingHint(
        Graha seventhLord, Rasi lagnaRasi, IReadOnlyList<PlanetPositionDto> ninePlanets)
    {
        string lordTamil = VedicNames.GrahaTamilNames.GetValueOrDefault(seventhLord, seventhLord.ToString());

        // Find 7th lord's house position for additional context
        int? seventhLordHouse = ninePlanets
            .FirstOrDefault(p => p.Graha == seventhLord)?.House;

        string houseHint = seventhLordHouse.HasValue
            ? $"{seventhLordHouse.Value}ஆம் பாவத்தில் உள்ள "
            : "";

        return $"{houseHint}{lordTamil} தசை/புக்தி காலங்கள் திருமணத்திற்கு சாதகமானவை. " +
               "7ஆம் பாவம் மற்றும் அதன் அதிபதி வலுவாக இருக்கும்போது திருமண யோகம் அமையும்.";
    }
}
