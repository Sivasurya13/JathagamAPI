using Jathagam.Domain.Enums;
using SwissEphNet;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Thin wrapper around SwissEphNet for all ephemeris calculations.
/// Uses the Moshier algorithm (no external data files required).
/// All longitude values are in degrees [0, 360).
/// </summary>
internal static class EphemerisCalculator
{
    // SwissEphNet planet IDs matching our Graha enum ordering
    private static readonly int[] GrahaToPlanetId =
    [
        SwissEph.SE_SUN,        // Graha.Sun
        SwissEph.SE_MOON,       // Graha.Moon
        SwissEph.SE_MARS,       // Graha.Mars
        SwissEph.SE_MERCURY,    // Graha.Mercury
        SwissEph.SE_JUPITER,    // Graha.Jupiter
        SwissEph.SE_VENUS,      // Graha.Venus
        SwissEph.SE_SATURN,     // Graha.Saturn
        SwissEph.SE_MEAN_NODE,  // Graha.Rahu (mean ascending node)
        -1                      // Graha.Ketu (computed as Rahu + 180°)
    ];

    private const int BaseFlags = SwissEph.SEFLG_MOSEPH | SwissEph.SEFLG_SPEED;
    private const int SiderealFlags = BaseFlags | SwissEph.SEFLG_SIDEREAL;

    /// <summary>Converts a UTC DateTime to Julian Day (UT).</summary>
    internal static double ToJulianDay(SwissEph swe, DateTime utc)
    {
        double h = utc.Hour + utc.Minute / 60.0 + utc.Second / 3600.0;
        return swe.swe_julday(utc.Year, utc.Month, utc.Day, h, SwissEph.SE_GREG_CAL);
    }

    /// <summary>Converts a Julian Day (UT) back to a UTC DateTime.</summary>
    internal static DateTime FromJulianDay(SwissEph swe, double jd)
    {
        int year = 0, month = 0, day = 0;
        double ut = 0;
        swe.swe_revjul(jd, SwissEph.SE_GREG_CAL, ref year, ref month, ref day, ref ut);
        int hour = (int)ut;
        int min = (int)((ut - hour) * 60);
        int sec = (int)(((ut - hour) * 60 - min) * 60);
        sec = Math.Min(sec, 59);
        return new DateTime(year, month, day, hour, min, sec, DateTimeKind.Utc);
    }

    /// <summary>
    /// Sets the sidereal mode and returns the ayanamsa value for the given Julian Day.
    /// </summary>
    internal static double SetSiderealMode(SwissEph swe, Ayanamsa ayanamsa, double jd)
    {
        int sweMode = ayanamsa switch
        {
            Ayanamsa.Lahiri              => SwissEph.SE_SIDM_LAHIRI,
            Ayanamsa.Raman               => SwissEph.SE_SIDM_RAMAN,
            Ayanamsa.KrishnamurtiPaddhati => SwissEph.SE_SIDM_KRISHNAMURTI,
            _                            => SwissEph.SE_SIDM_LAHIRI
        };
        swe.swe_set_sid_mode(sweMode, 0, 0);
        return swe.swe_get_ayanamsa_ut(jd);
    }

    /// <summary>
    /// Calculates sidereal longitude for all 9 Grahas.
    /// Returns array indexed by (int)Graha with (longitude, speedPerDay, isRetrograde).
    /// </summary>
    internal static (double Longitude, double Speed, bool IsRetrograde)[] CalculatePlanets(
        SwissEph swe, double jd)
    {
        var results = new (double Longitude, double Speed, bool IsRetrograde)[9];
        double[] xx = new double[6];
        string serr = "";

        for (int i = 0; i < 9; i++)
        {
            var graha = (Graha)i;

            if (graha == Graha.Ketu)
            {
                // Ketu is always exactly opposite to Rahu
                double rahuLong = results[(int)Graha.Rahu].Longitude;
                results[i] = ((rahuLong + 180.0) % 360.0, results[(int)Graha.Rahu].Speed, false);
                continue;
            }

            int planetId = GrahaToPlanetId[i];
            int ret = swe.swe_calc_ut(jd, planetId, SiderealFlags, xx, ref serr);
            if (ret < 0) throw new InvalidOperationException($"SwissEph error for {graha}: {serr}");

            double longitude = NormalizeDegrees(xx[0]);
            double speed = xx[3];        // degrees per day
            bool retrograde = speed < 0; // negative speed = retrograde

            results[i] = (longitude, Math.Abs(speed), retrograde);
        }

        return results;
    }

    /// <summary>
    /// Calculates the sidereal Ascendant (Lagna) using the Placidus house system.
    /// Returns tropical ascendant minus ayanamsa, normalised to [0, 360).
    /// </summary>
    internal static double CalculateAscendant(SwissEph swe, double jd, double latitude,
        double longitude, double ayanamsaValue)
    {
        double[] cusps = new double[13];
        double[] ascmc = new double[10];

        // 'P' = Placidus (most common for generating accurate Lagna degree)
        swe.swe_houses(jd, latitude, longitude, 'P', cusps, ascmc);

        double tropicalAsc = ascmc[0];
        return NormalizeDegrees(tropicalAsc - ayanamsaValue);
    }

    /// <summary>
    /// Finds sunrise or sunset Julian Day (UT) on the given search-start JD.
    /// </summary>
    /// <param name="searchFromJd">JD to begin searching (typically local midnight UT).</param>
    /// <param name="latitude">Geographic latitude, North positive.</param>
    /// <param name="longitude">Geographic longitude, East positive.</param>
    /// <param name="calcSunrise">True = sunrise, false = sunset.</param>
    internal static double? CalculateSunriseSunset(
        SwissEph swe, double searchFromJd, double latitude, double longitude, bool calcSunrise)
    {
        double[] geopos = [(double)longitude, (double)latitude, 0.0];
        double tret = 0;
        string serr = "";
        int rsmi = calcSunrise ? SwissEph.SE_CALC_RISE : SwissEph.SE_CALC_SET;

        int ret = swe.swe_rise_trans(
            searchFromJd, SwissEph.SE_SUN, "", SwissEph.SEFLG_MOSEPH,
            rsmi, geopos, 1013.25, 15.0, ref tret, ref serr);

        return ret == 0 ? tret : null;
    }

    /// <summary>Returns the day of week (0=Monday … 6=Sunday) for the given JD.</summary>
    internal static int DayOfWeek(SwissEph swe, double jd) => swe.swe_day_of_week(jd);

    internal static double NormalizeDegrees(double deg)
    {
        deg %= 360.0;
        return deg < 0 ? deg + 360.0 : deg;
    }
}
