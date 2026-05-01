using Jathagam.Domain.Enums;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Maps sidereal longitudes to Rasi (zodiac sign).
/// Each Rasi spans exactly 30° starting from Mesha at 0°.
/// </summary>
internal static class RasiMapper
{
    /// <summary>
    /// Returns the Rasi (1-12) for a given sidereal longitude [0, 360).
    /// </summary>
    internal static Rasi GetRasi(double siderealLongitude)
    {
        int index = (int)(siderealLongitude / 30.0);
        // Clamp to 0-11 in case longitude is exactly 360
        index = Math.Clamp(index, 0, 11);
        return (Rasi)(index + 1);
    }

    /// <summary>
    /// Returns the degree within the Rasi [0, 30).
    /// </summary>
    internal static double GetDegreeInRasi(double siderealLongitude)
        => siderealLongitude % 30.0;

    /// <summary>
    /// Returns the element (Fire/Earth/Air/Water) for the given Rasi.
    /// Fire: 1,5,9 | Earth: 2,6,10 | Air: 3,7,11 | Water: 4,8,12
    /// </summary>
    internal static RasiElement GetElement(Rasi rasi)
    {
        return ((int)rasi % 4) switch
        {
            1 => RasiElement.Fire,
            2 => RasiElement.Earth,
            3 => RasiElement.Air,
            0 => RasiElement.Water,
            _ => RasiElement.Fire
        };
    }

    /// <summary>Modality: Cardinal=1,4,7,10  Fixed=2,5,8,11  Mutable=3,6,9,12</summary>
    internal static RasiModality GetModality(Rasi rasi)
    {
        return (((int)rasi - 1) % 3) switch
        {
            0 => RasiModality.Cardinal,
            1 => RasiModality.Fixed,
            2 => RasiModality.Mutable,
            _ => RasiModality.Cardinal
        };
    }
}

internal enum RasiElement { Fire, Earth, Air, Water }
internal enum RasiModality { Cardinal, Fixed, Mutable }
