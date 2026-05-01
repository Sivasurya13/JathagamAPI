using Jathagam.Domain.Enums;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Maps sidereal longitudes to Nakshatra (lunar mansion) and Pada (quarter).
/// 27 Nakshatras each spanning 13°20' (13.3333…°). 4 Padas each of 3°20'.
/// </summary>
internal static class NakshatraMapper
{
    internal const double NakshatraSpan = 360.0 / 27.0; // 13.3333…°
    internal const double PadaSpan = NakshatraSpan / 4.0; // 3.3333…°

    /// <summary>
    /// Returns the Nakshatra (1-27) for the given sidereal longitude.
    /// </summary>
    internal static Nakshatra GetNakshatra(double siderealLongitude)
    {
        int index = (int)(siderealLongitude / NakshatraSpan);
        index = Math.Clamp(index, 0, 26);
        return (Nakshatra)(index + 1);
    }

    /// <summary>
    /// Returns the Pada (1-4) within the Nakshatra.
    /// </summary>
    internal static int GetPada(double siderealLongitude)
    {
        double posInNakshatra = siderealLongitude % NakshatraSpan;
        int pada = (int)(posInNakshatra / PadaSpan) + 1;
        return Math.Clamp(pada, 1, 4);
    }

    /// <summary>
    /// Returns both Nakshatra and Pada in a single pass.
    /// </summary>
    internal static (Nakshatra Nakshatra, int Pada) GetNakshatraPada(double siderealLongitude)
        => (GetNakshatra(siderealLongitude), GetPada(siderealLongitude));

    /// <summary>
    /// Returns the degree of the Moon within its Nakshatra [0, NakshatraSpan).
    /// Used for Vimshottari balance calculation.
    /// </summary>
    internal static double GetPositionInNakshatra(double siderealLongitude)
        => siderealLongitude % NakshatraSpan;
}
