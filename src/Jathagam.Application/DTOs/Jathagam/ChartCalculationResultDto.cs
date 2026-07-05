using Jathagam.Domain.Enums;

namespace Jathagam.Application.DTOs.Jathagam;

/// <summary>
/// Janma (birth) Nakshatra summary derived from the Moon's sidereal longitude.
/// Includes Tamil display strings so the frontend never needs to localise internally.
/// </summary>
public record JanmaNakshatraDto(
    Nakshatra Nakshatra,
    string NakshatraTamil,
    string NakshatraEnglish,
    int Pada,
    string PadaTamilLabel,
    decimal MoonLongitude,
    string NakshatraLord
);

public record ChartCalculationResultDto(
    decimal JulianDay,
    Ayanamsa Ayanamsa,
    decimal AyanamsaValue,
    LagnaDto Lagna,
    JanmaNakshatraDto JanmaNakshatra,
    IReadOnlyList<PlanetPositionDto> PlanetaryPositions,
    IReadOnlyList<HousePositionDto> HousePositions,
    ChartDataDto ChartData,
    PanchangamDto Panchangam,
    IReadOnlyList<DashaDto> MahaDashas,
    IReadOnlyList<YogaDto> Yogas,
    IReadOnlyList<DoshaDto> Doshas,
    NumerologyDto Numerology,
    MarriageSuggestionsDto MarriageSuggestions,
    VastuDetailsDto VastuDetails,
    AshtakavargaDto Ashtakavarga
);

public record LagnaDto(
    Rasi Rasi,
    decimal Longitude,
    string Lord,
    Rasi NavamsaRasi
);

public record PlanetPositionDto(
    Graha Graha,
    Rasi Rasi,
    decimal Longitude,
    decimal DegreeInRasi,
    Nakshatra Nakshatra,
    int Pada,
    int House,
    bool IsRetrograde,
    decimal SpeedPerDay,
    Rasi NavamsaRasi,
    string NakshatraTamil,
    string PadaTamilLabel,
    string SignLord,
    string NakshatraLord
);

public record HousePositionDto(
    int HouseNumber,
    Rasi Rasi,
    decimal CuspLongitude
);

public record ChartDataDto(
    IReadOnlyList<ChartCellDto> SouthIndianCells,
    IReadOnlyList<ChartCellDto>? NorthIndianCells,
    IReadOnlyList<ChartCellDto> NavamsaSouthIndianCells
);

public record ChartCellDto(
    int Position,
    Rasi Rasi,
    bool IsLagna,
    IReadOnlyList<string> Grahas
);

public record PanchangamDto(
    int Tithi,
    string TithiName,
    int Yoga,
    string YogaName,
    int Karana,
    string KaranaName,
    Nakshatra Nakshatra,
    int Vara,
    string VaraName,
    DateTime SunriseUtc,
    DateTime SunsetUtc,
    bool IsAmavasai,
    bool IsPournami
);

public record DashaDto(
    Graha Graha,
    DateOnly StartDate,
    DateOnly EndDate,
    IReadOnlyList<AntaraDashaDto> Antaras
);

public record AntaraDashaDto(
    Graha Graha,
    DateOnly StartDate,
    DateOnly EndDate
);

public record YogaDto(
    string Name,
    bool IsPresent,
    string DescriptionKey,
    int Strength
);

public record DoshaDto(
    string Name,
    bool IsPresent,
    int Severity,
    string DescriptionKey
);
