using Jathagam.Domain.Enums;

namespace Jathagam.Services.Astrology.Constants;

/// <summary>
/// Vimshottari Dasha constants.
/// 120-year cycle beginning from the lord of the Moon's birth nakshatra.
/// </summary>
internal static class DashaConstants
{
    /// <summary>
    /// Ordered sequence of Dasha lords in the Vimshottari cycle.
    /// The cycle starts with Ketu and repeats every 9 lords.
    /// </summary>
    internal static readonly Graha[] DashaSequence =
    [
        Graha.Ketu,     // 7 years
        Graha.Venus,    // 20 years
        Graha.Sun,      // 6 years
        Graha.Moon,     // 10 years
        Graha.Mars,     // 7 years
        Graha.Rahu,     // 18 years
        Graha.Jupiter,  // 16 years
        Graha.Saturn,   // 19 years
        Graha.Mercury   // 17 years
    ];

    /// <summary>
    /// Duration in years for each Maha Dasha lord (parallel to DashaSequence).
    /// </summary>
    internal static readonly double[] DashaYears = [7, 20, 6, 10, 7, 18, 16, 19, 17];

    /// <summary>Total Vimshottari cycle = 120 years.</summary>
    internal const double TotalCycleYears = 120.0;

    /// <summary>Days per Julian year used for date arithmetic.</summary>
    internal const double DaysPerYear = 365.25;

    /// <summary>
    /// Returns the Dasha sequence index (0-8) for a given nakshatra (1-27).
    /// Formula: (nakshatra - 1) % 9
    /// </summary>
    internal static int GetDashaLordIndex(int nakshatra) => (nakshatra - 1) % 9;
}
