namespace Jathagam.Application.DTOs.Jathagam;

/// <summary>
/// Vastu (directional Vedic energy) details derived from the Lagna Rasi and its lord.
/// </summary>
public record VastuDetailsDto(
    string EntranceDirection,
    string EntranceDirectionTamil,
    IReadOnlyList<string> LuckyColors,
    IReadOnlyList<string> LuckyColorsTamil,
    string Deity,
    string DeityTamil,
    string LagnaLord,
    string LagnaLordTamil
);
