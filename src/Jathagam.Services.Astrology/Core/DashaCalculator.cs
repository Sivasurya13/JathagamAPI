using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Vimshottari Dasha / Antara Dasha calculator.
///
/// Algorithm:
///  1. Find Moon's Nakshatra at birth → determines the starting Maha Dasha lord.
///  2. Compute the balance of the starting dasha from the fraction of the
///     Nakshatra remaining at the moment of birth.
///  3. Generate all 9 Maha Dashas from birth date.
///  4. Within each Maha Dasha generate 9 Antara Dashas (same cyclic sequence).
/// </summary>
internal static class DashaCalculator
{
    /// <summary>
    /// Calculates the full Vimshottari Dasha tree (9 Maha Dashas × 9 Antaras).
    /// </summary>
    /// <param name="birthDate">Date of birth (local calendar).</param>
    /// <param name="moonSiderealLongitude">Moon's sidereal longitude in degrees.</param>
    internal static IReadOnlyList<DashaDto> Calculate(DateOnly birthDate, double moonSiderealLongitude)
    {
        // --- 1. Determine starting Dasha lord ---
        double nakshatraSpan = NakshatraMapper.NakshatraSpan;
        int nakshatraIdx = (int)(moonSiderealLongitude / nakshatraSpan); // 0-26
        nakshatraIdx = Math.Clamp(nakshatraIdx, 0, 26);
        int nakshatra1Based = nakshatraIdx + 1;                          // 1-27

        int startSequenceIdx = DashaConstants.GetDashaLordIndex(nakshatra1Based); // 0-8

        // --- 2. Balance of first Maha Dasha ---
        double posInNakshatra = moonSiderealLongitude % nakshatraSpan;
        double remaining = (nakshatraSpan - posInNakshatra) / nakshatraSpan; // 0–1
        double balanceDays = remaining * DashaConstants.DashaYears[startSequenceIdx]
                             * DashaConstants.DaysPerYear;

        // --- 3. Build Maha Dashas ---
        var dashas = new List<DashaDto>(9);
        DateTime currentStart = birthDate.ToDateTime(TimeOnly.MinValue); // local midnight

        for (int i = 0; i < 9; i++)
        {
            int seqIdx = (startSequenceIdx + i) % 9;
            Graha mahaLord = DashaConstants.DashaSequence[seqIdx];

            // First dasha uses the balance; subsequent ones use full duration
            double durationDays = i == 0
                ? balanceDays
                : DashaConstants.DashaYears[seqIdx] * DashaConstants.DaysPerYear;

            DateTime currentEnd = currentStart.AddDays(durationDays);

            // --- 4. Antara Dashas ---
            var antaras = BuildAntaras(currentStart, durationDays, seqIdx);

            dashas.Add(new DashaDto(
                mahaLord,
                DateOnly.FromDateTime(currentStart),
                DateOnly.FromDateTime(currentEnd),
                antaras));

            currentStart = currentEnd;
        }

        return dashas;
    }

    private static IReadOnlyList<AntaraDashaDto> BuildAntaras(
        DateTime mahaStart, double mahaDurationDays, int mahaSeqIdx)
    {
        var antaras = new List<AntaraDashaDto>(9);
        DateTime antaraStart = mahaStart;

        for (int j = 0; j < 9; j++)
        {
            int antaraSeqIdx = (mahaSeqIdx + j) % 9;
            Graha antaraLord = DashaConstants.DashaSequence[antaraSeqIdx];

            // Antara duration is proportional to the Maha duration
            double antaraDays = mahaDurationDays
                * DashaConstants.DashaYears[antaraSeqIdx]
                / DashaConstants.TotalCycleYears;

            DateTime antaraEnd = antaraStart.AddDays(antaraDays);

            antaras.Add(new AntaraDashaDto(
                antaraLord,
                DateOnly.FromDateTime(antaraStart),
                DateOnly.FromDateTime(antaraEnd)));

            antaraStart = antaraEnd;
        }

        return antaras;
    }
}
