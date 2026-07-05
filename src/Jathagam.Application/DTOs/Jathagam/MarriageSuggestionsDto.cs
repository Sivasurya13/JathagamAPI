namespace Jathagam.Application.DTOs.Jathagam;

/// <summary>
/// Marriage compatibility hints derived from the 7th house and Janma Nakshatra.
/// </summary>
public record MarriageSuggestionsDto(
    IReadOnlyList<string> LuckyMonths,
    IReadOnlyList<string> LuckyMonthsTamil,
    string Direction,
    string DirectionTamil,
    IReadOnlyList<string> CompatibleNakshatras,
    IReadOnlyList<string> CompatibleNakshatrasTamil,
    string MarriageTimingHint,
    string SeventhHouseLord,
    string SeventhHouseLordTamil,
    string SeventhHouseRasi,
    string SeventhHouseRasiTamil
);
