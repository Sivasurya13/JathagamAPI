using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Calculates Ashtakavarga benefic-point scores for the Sun and Moon.
///
/// Algorithm (Brihat Parashara Hora Shastra):
///   For each of the 12 target Rasis T and for each of the 8 contributors C
///   (7 planets + Lagna):
///     h = ((int)T − (int)C_rasi + 12) % 12 + 1   (house of T from C, 1-indexed)
///     if h is in BeneficTable[planet][contributor] → +1 point for T
///
/// Each planet's benefic tables are fixed per Parashara tradition.
/// Sun total across 12 Rasis = 48 (theoretical max);
/// Moon total = 49 (theoretical max).
/// </summary>
internal static class AshtakavargaCalculator
{
    // ── Benefic positions FROM each contributor FOR the Sun ───────────────────
    // Key = contributor Graha (or -1 for Lagna); Value = set of benefic houses (1-12)
    private static readonly Dictionary<int, HashSet<int>> SunBeneficTable = new()
    {
        [(int)Graha.Sun]     = [1, 2, 4, 7, 8, 9, 10, 11],
        [(int)Graha.Moon]    = [3, 6, 10, 11],
        [(int)Graha.Mars]    = [1, 2, 4, 7, 8, 9, 10, 11],
        [(int)Graha.Mercury] = [3, 5, 6, 9, 10, 11, 12],
        [(int)Graha.Jupiter] = [5, 6, 9, 11],
        [(int)Graha.Venus]   = [6, 7, 12],
        [(int)Graha.Saturn]  = [1, 2, 4, 7, 8, 9, 10, 11],
        [-1]                 = [1, 2, 4, 7, 8, 9, 10, 11],   // Lagna
    };

    // ── Benefic positions FROM each contributor FOR the Moon ─────────────────
    private static readonly Dictionary<int, HashSet<int>> MoonBeneficTable = new()
    {
        [(int)Graha.Sun]     = [3, 6, 7, 8, 10, 11],
        [(int)Graha.Moon]    = [1, 3, 6, 7, 10, 11],
        [(int)Graha.Mars]    = [2, 3, 5, 6, 9, 10, 11],
        [(int)Graha.Mercury] = [1, 3, 4, 5, 7, 8, 10, 11],
        [(int)Graha.Jupiter] = [1, 4, 7, 8, 10, 11],
        [(int)Graha.Venus]   = [3, 4, 5, 7, 9, 10, 11],
        [(int)Graha.Saturn]  = [3, 5, 6, 11],
        [-1]                 = [3, 6, 10, 11],                // Lagna
    };

    internal static AshtakavargaDto Calculate(
        IReadOnlyList<PlanetPositionDto> ninePlanets,
        Rasi lagnaRasi)
    {
        var sunRows  = ComputeRows(SunBeneficTable,  ninePlanets, lagnaRasi);
        var moonRows = ComputeRows(MoonBeneficTable, ninePlanets, lagnaRasi);

        return new AshtakavargaDto(
            SunAshtakavarga:  sunRows,
            MoonAshtakavarga: moonRows,
            SunTotal:         sunRows.Sum(r => r.Points),
            MoonTotal:        moonRows.Sum(r => r.Points)
        );
    }

    private static IReadOnlyList<AshtakavargaRowDto> ComputeRows(
        Dictionary<int, HashSet<int>> beneficTable,
        IReadOnlyList<PlanetPositionDto> ninePlanets,
        Rasi lagnaRasi)
    {
        // Build contributor Rasi map: 7 planets (keys 0-8) + Lagna (key -1)
        var contributorRasi = new Dictionary<int, int>(8);
        for (int i = 0; i < 9; i++)
        {
            if (i != (int)Graha.Ketu) // Ketu is computed from Rahu, both tracked
                contributorRasi[i] = (int)ninePlanets[i].Rasi - 1; // 0-indexed
        }
        // Ketu is index 8
        contributorRasi[(int)Graha.Ketu] = (int)ninePlanets[(int)Graha.Ketu].Rasi - 1;
        contributorRasi[-1] = (int)lagnaRasi - 1; // Lagna, 0-indexed

        var rows = new List<AshtakavargaRowDto>(12);

        for (int rasiIdx = 0; rasiIdx < 12; rasiIdx++) // target Rasi 0-11
        {
            int points = 0;

            foreach (var (contributorKey, contributorRasiIdx) in contributorRasi)
            {
                if (!beneficTable.ContainsKey(contributorKey)) continue;

                int h = (rasiIdx - contributorRasiIdx + 12) % 12 + 1; // 1-12
                if (beneficTable[contributorKey].Contains(h))
                    points++;
            }

            var rasi = (Rasi)(rasiIdx + 1);
            rows.Add(new AshtakavargaRowDto(
                Rasi:      rasi,
                RasiTamil: VedicNames.RasiTamilNames.GetValueOrDefault(rasi, rasi.ToString()),
                Points:    points
            ));
        }

        return rows;
    }
}
