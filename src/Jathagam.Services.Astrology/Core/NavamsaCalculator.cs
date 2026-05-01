using Jathagam.Domain.Enums;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Calculates the Navamsa (D9) divisional chart position.
///
/// Each Rasi (30°) is divided into 9 equal parts of 3°20' each (one Navamsa = one Pada).
/// The starting Navamsa sign for each Rasi is determined by its element:
///   Fire  signs (1,5,9):   starts from Mesha    (1)
///   Earth signs (2,6,10):  starts from Makara   (10)
///   Air   signs (3,7,11):  starts from Tula     (7)
///   Water signs (4,8,12):  starts from Kataka   (4)
/// </summary>
internal static class NavamsaCalculator
{
    private const double NavamsaSpan = 30.0 / 9.0; // 3.3333…°

    // Starting Navamsa Rasi (1-based) for each main Rasi (index 0 = Mesha)
    private static readonly int[] NavamsaStartRasi =
    [
        1,   // Mesha      (Fire)   → starts Mesha
        10,  // Rishabha   (Earth)  → starts Makara
        7,   // Mithuna    (Air)    → starts Tula
        4,   // Kataka     (Water)  → starts Kataka
        1,   // Simha      (Fire)   → starts Mesha
        10,  // Kanya      (Earth)  → starts Makara
        7,   // Tula       (Air)    → starts Tula
        4,   // Vrishchika (Water)  → starts Kataka
        1,   // Dhanus     (Fire)   → starts Mesha
        10,  // Makara     (Earth)  → starts Makara
        7,   // Kumbha     (Air)    → starts Tula
        4    // Meena      (Water)  → starts Kataka
    ];

    /// <summary>
    /// Returns the Navamsa (D9) Rasi for the given sidereal longitude.
    /// </summary>
    internal static Rasi GetNavamsaRasi(double siderealLongitude)
    {
        // Which main Rasi (0-indexed)?
        int mainRasiIdx = (int)(siderealLongitude / 30.0);
        mainRasiIdx = Math.Clamp(mainRasiIdx, 0, 11);

        // Which Navamsa within the Rasi (0-8)?
        double degInRasi = siderealLongitude % 30.0;
        int navamsaOffset = (int)(degInRasi / NavamsaSpan);
        navamsaOffset = Math.Clamp(navamsaOffset, 0, 8);

        // Starting Rasi (1-based) → convert to 0-based, add offset, wrap
        int startRasi0 = NavamsaStartRasi[mainRasiIdx] - 1;
        int navamsaRasi0 = (startRasi0 + navamsaOffset) % 12;

        return (Rasi)(navamsaRasi0 + 1);
    }
}
