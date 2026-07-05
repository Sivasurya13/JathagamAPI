namespace Jathagam.Application.DTOs.Jathagam;

/// <summary>
/// Vedic numerology values derived from the date of birth and Lagna lord.
/// </summary>
public record NumerologyDto(
    int BirthNumber,
    int DestinyNumber,
    int JathagaNumber,
    string BirthNumberMeaning,
    string DestinyNumberMeaning,
    string JathagaMeaning
);
