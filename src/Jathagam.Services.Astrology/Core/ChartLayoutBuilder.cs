using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Builds the visual chart grid data for South Indian and North Indian chart styles.
///
/// South Indian (4×4 grid, Rasi positions fixed):
///   [Meena][Mesha][Rishabha][Mithuna]
///   [Kumbha][    ][        ][Kataka ]
///   [Makara][    ][        ][Simha  ]
///   [Dhanus][Vrishchika][Tula][Kanya]
///
/// North Indian (4×4 grid, house positions fixed):
///   [H12][H1][H2][H3]
///   [H11][  ][  ][H4]
///   [H10][  ][  ][H5]
///   [H9 ][H8][H7][H6]
/// </summary>
internal static class ChartLayoutBuilder
{
    // South Indian: position (0-15) → Rasi (null = center placeholder)
    private static readonly Rasi?[] SouthPositionRasi =
    [
        Rasi.Meena,        // 0  top-left
        Rasi.Mesha,        // 1
        Rasi.Rishabha,     // 2
        Rasi.Mithuna,      // 3  top-right
        Rasi.Kumbha,       // 4
        null,              // 5  center
        null,              // 6  center
        Rasi.Kataka,       // 7
        Rasi.Makara,       // 8
        null,              // 9  center
        null,              // 10 center
        Rasi.Simha,        // 11
        Rasi.Dhanus,       // 12 bottom-left
        Rasi.Vrishchika,   // 13
        Rasi.Tula,         // 14
        Rasi.Kanya         // 15 bottom-right
    ];

    // North Indian: position (0-15) → house number (0 = center placeholder)
    private static readonly int[] NorthPositionHouse =
    [
        12,  // 0  top-left
        1,   // 1  House 1 (Lagna)
        2,   // 2
        3,   // 3  top-right
        11,  // 4
        0,   // 5  center
        0,   // 6  center
        4,   // 7
        10,  // 8
        0,   // 9  center
        0,   // 10 center
        5,   // 11
        9,   // 12 bottom-left
        8,   // 13
        7,   // 14
        6    // 15 bottom-right
    ];

    internal static ChartDataDto Build(
        Rasi lagnaRasi,
        Rasi navamsaLagnaRasi,
        IReadOnlyList<PlanetPositionDto> positions,
        ChartStyle style)
    {
        var southCells   = BuildSouthIndian(lagnaRasi, positions);
        var northCells   = style == ChartStyle.North
            ? BuildNorthIndian(lagnaRasi, positions)
            : null;
        var navamsaCells = BuildNavamsaSouthIndian(navamsaLagnaRasi, positions);

        return new ChartDataDto(southCells, northCells, navamsaCells);
    }

    private static IReadOnlyList<ChartCellDto> BuildSouthIndian(
        Rasi lagnaRasi, IReadOnlyList<PlanetPositionDto> positions)
    {
        var cells = new List<ChartCellDto>(12);

        for (int pos = 0; pos < 16; pos++)
        {
            Rasi? rasi = SouthPositionRasi[pos];
            if (rasi is null) continue; // skip center cells

            var grahasInCell = positions
                .Where(p => p.Rasi == rasi)
                .Select(p => VedicNames.GrahaName(p.Graha))
                .ToList();

            cells.Add(new ChartCellDto(pos, rasi.Value, rasi == lagnaRasi, grahasInCell));
        }

        return cells;
    }

    private static IReadOnlyList<ChartCellDto> BuildNorthIndian(
        Rasi lagnaRasi, IReadOnlyList<PlanetPositionDto> positions)
    {
        var cells = new List<ChartCellDto>(12);
        int lagnaRasiIdx = (int)lagnaRasi - 1; // 0-based

        for (int pos = 0; pos < 16; pos++)
        {
            int house = NorthPositionHouse[pos];
            if (house == 0) continue; // center placeholder

            // Rasi for this house given the lagna
            int rasiIdx = (lagnaRasiIdx + house - 1) % 12;
            var rasi = (Rasi)(rasiIdx + 1);

            var grahasInCell = positions
                .Where(p => p.Rasi == rasi)
                .Select(p => VedicNames.GrahaName(p.Graha))
                .ToList();

            cells.Add(new ChartCellDto(pos, rasi, house == 1, grahasInCell));
        }

        return cells;
    }

    /// <summary>
    /// Builds the D9 (Navamsa) South Indian chart grid.
    /// Uses each planet's NavamsaRasi (already computed) instead of its Rasi.
    /// The cell whose Rasi equals <paramref name="navamsaLagnaRasi"/> is flagged IsLagna.
    /// </summary>
    private static IReadOnlyList<ChartCellDto> BuildNavamsaSouthIndian(
        Rasi navamsaLagnaRasi, IReadOnlyList<PlanetPositionDto> positions)
    {
        var cells = new List<ChartCellDto>(12);

        for (int pos = 0; pos < 16; pos++)
        {
            Rasi? rasi = SouthPositionRasi[pos];
            if (rasi is null) continue; // skip center cells

            var grahasInCell = positions
                .Where(p => p.NavamsaRasi == rasi)
                .Select(p => VedicNames.GrahaName(p.Graha))
                .ToList();

            cells.Add(new ChartCellDto(pos, rasi.Value, rasi == navamsaLagnaRasi, grahasInCell));
        }

        return cells;
    }
}
