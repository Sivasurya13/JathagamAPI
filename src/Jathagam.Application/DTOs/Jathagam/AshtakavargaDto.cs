using Jathagam.Domain.Enums;

namespace Jathagam.Application.DTOs.Jathagam;

/// <summary>
/// Ashtakavarga scores for the Sun and Moon across all 12 Rasis.
/// Based on the Parashara Brihat Parashara Hora Shastra benefic-point tables.
/// </summary>
public record AshtakavargaDto(
    IReadOnlyList<AshtakavargaRowDto> SunAshtakavarga,
    IReadOnlyList<AshtakavargaRowDto> MoonAshtakavarga,
    int SunTotal,
    int MoonTotal
);

/// <summary>
/// Benefic score for one Rasi in an Ashtakavarga chart.
/// </summary>
public record AshtakavargaRowDto(
    Rasi Rasi,
    string RasiTamil,
    int Points
);
