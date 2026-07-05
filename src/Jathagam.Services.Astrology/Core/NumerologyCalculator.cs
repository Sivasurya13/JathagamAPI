using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Vedic/Tamil numerology calculator.
///
/// Birth Number  : Reduce the birth-day digits to a single digit (1–9).
/// Destiny Number: Reduce all digits of the full date of birth to a single digit.
/// Jathaga Number: The Chaldean planet-number of the Lagna (Ascendant) lord.
///                 (Sun=1, Moon=2, Jupiter=3, Rahu=4, Mercury=5, Venus=6, Ketu=7, Saturn=8, Mars=9)
/// </summary>
internal static class NumerologyCalculator
{
    private static readonly Dictionary<int, string> NumberMeanings = new()
    {
        [1] = "Leadership, independence and originality",
        [2] = "Cooperation, diplomacy and sensitivity",
        [3] = "Creativity, expression and joy",
        [4] = "Stability, discipline and hard work",
        [5] = "Freedom, adventure and versatility",
        [6] = "Love, harmony and responsibility",
        [7] = "Wisdom, spirituality and introspection",
        [8] = "Power, ambition and material success",
        [9] = "Compassion, completion and universal love",
    };

    internal static NumerologyDto Calculate(DateOnly birthDate, Rasi lagnaRasi)
    {
        int birthNumber   = ReduceToSingleDigit(SumDigits(birthDate.Day));
        int destinyNumber = ReduceToSingleDigit(
            SumDigits(birthDate.Day) + SumDigits(birthDate.Month) + SumDigits(birthDate.Year));

        Graha lagnaLord    = VedicNames.RasiLord[lagnaRasi];
        int jathagaNumber  = VedicNames.PlanetNumbers[lagnaLord];

        return new NumerologyDto(
            BirthNumber:         birthNumber,
            DestinyNumber:       destinyNumber,
            JathagaNumber:       jathagaNumber,
            BirthNumberMeaning:  NumberMeanings.GetValueOrDefault(birthNumber, ""),
            DestinyNumberMeaning: NumberMeanings.GetValueOrDefault(destinyNumber, ""),
            JathagaMeaning:      NumberMeanings.GetValueOrDefault(jathagaNumber, "")
        );
    }

    /// <summary>
    /// Reduces a number to a single digit (1–9) by summing its digits repeatedly.
    /// </summary>
    internal static int ReduceToSingleDigit(int n)
    {
        while (n > 9)
            n = SumDigits(n);
        return n == 0 ? 9 : n;
    }

    /// <summary>Returns the digit-sum of a non-negative integer.</summary>
    internal static int SumDigits(int n)
    {
        int sum = 0;
        int abs = Math.Abs(n);
        while (abs > 0)
        {
            sum += abs % 10;
            abs /= 10;
        }
        return sum;
    }
}
