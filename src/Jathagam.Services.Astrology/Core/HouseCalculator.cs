using Jathagam.Domain.Enums;
using Jathagam.Application.DTOs.Jathagam;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Whole Sign House system — the standard for South Indian Vedic astrology.
/// The sign containing the Ascendant is House 1; each subsequent sign is the next house.
/// House cusp longitude = the start of that Rasi (house number − 1) × 30°.
/// </summary>
internal static class HouseCalculator
{
    /// <summary>
    /// Returns the Bhava (house) number (1-12) for a planet in <paramref name="planetRasi"/>
    /// given that the Lagna (Ascendant) is in <paramref name="lagnaRasi"/>.
    /// </summary>
    internal static int GetHouseNumber(Rasi planetRasi, Rasi lagnaRasi)
    {
        int diff = (int)planetRasi - (int)lagnaRasi;
        int house = ((diff % 12) + 12) % 12 + 1;
        return house;
    }

    /// <summary>
    /// Builds the 12 HousePositionDtos for the whole-sign system.
    /// The cusp of each house is the 0° point of that house's Rasi.
    /// </summary>
    internal static IReadOnlyList<HousePositionDto> BuildHousePositions(Rasi lagnaRasi)
    {
        var positions = new List<HousePositionDto>(12);
        int lagnaRasiIdx = (int)lagnaRasi - 1; // 0-based

        for (int house = 1; house <= 12; house++)
        {
            int rasiIdx = (lagnaRasiIdx + house - 1) % 12;
            var rasi = (Rasi)(rasiIdx + 1);
            decimal cuspLongitude = (decimal)(rasiIdx * 30.0);
            positions.Add(new HousePositionDto(house, rasi, cuspLongitude));
        }

        return positions;
    }
}
