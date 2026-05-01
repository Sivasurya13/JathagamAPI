using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;
using SwissEphNet;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Calculates the five limbs of the Panchangam:
///   Tithi  – lunar day (1-30)
///   Nakshatra – Moon's nakshatra at birth (from NakshatraMapper)
///   Yoga   – luni-solar yoga (1-27)
///   Karana – half-tithi (1-11)
///   Vara   – weekday (0=Monday … 6=Sunday per SwissEphNet convention)
/// Also calculates sunrise and sunset (UTC) for the birth date using swe_rise_trans.
/// </summary>
internal static class PanchangamCalculator
{
    /// <param name="swe">SwissEph instance with sidereal mode already set.</param>
    /// <param name="jd">Julian Day of birth (UT).</param>
    /// <param name="sunLongitude">Sun's sidereal longitude in degrees.</param>
    /// <param name="moonLongitude">Moon's sidereal longitude in degrees.</param>
    /// <param name="latitude">Geographic latitude (N positive).</param>
    /// <param name="longitude">Geographic longitude (E positive).</param>
    /// <param name="midnightJd">JD of local midnight on the birth date (for sunrise search).</param>
    internal static PanchangamDto Calculate(
        SwissEph swe,
        double jd,
        double sunLongitude,
        double moonLongitude,
        double latitude,
        double longitude,
        double midnightJd)
    {
        // --- Tithi ---
        double moonMinusSun = EphemerisCalculator.NormalizeDegrees(moonLongitude - sunLongitude);
        int tithi = (int)(moonMinusSun / 12.0) + 1;
        tithi = Math.Clamp(tithi, 1, 30);

        // --- Yoga ---
        double sumLong = (sunLongitude + moonLongitude) % 360.0;
        int yoga = (int)(sumLong / NakshatraMapper.NakshatraSpan) + 1;
        yoga = Math.Clamp(yoga, 1, 27);

        // --- Karana ---
        // Half-tithis: 0-59 (60 half-tithis total per lunar month)
        int halfTithi = (int)(moonMinusSun / 6.0);
        string karanaName = GetKaranaName(halfTithi);
        int karanaNumber = GetKaranaNumber(halfTithi);

        // --- Nakshatra (Moon's) ---
        var (nakshatra, _) = NakshatraMapper.GetNakshatraPada(moonLongitude);

        // --- Vara (weekday) ---
        int vara = EphemerisCalculator.DayOfWeek(swe, jd);

        // --- Sunrise / Sunset ---
        DateTime sunriseUtc = DateTime.UtcNow;
        DateTime sunsetUtc = DateTime.UtcNow;

        double? sunriseJd = EphemerisCalculator.CalculateSunriseSunset(
            swe, midnightJd, latitude, longitude, calcSunrise: true);
        double? sunsetJd = EphemerisCalculator.CalculateSunriseSunset(
            swe, midnightJd, latitude, longitude, calcSunrise: false);

        if (sunriseJd.HasValue) sunriseUtc = EphemerisCalculator.FromJulianDay(swe, sunriseJd.Value);
        if (sunsetJd.HasValue) sunsetUtc = EphemerisCalculator.FromJulianDay(swe, sunsetJd.Value);

        return new PanchangamDto(
            Tithi: tithi,
            TithiName: VedicNames.TithiNames[tithi],
            Yoga: yoga,
            YogaName: VedicNames.YogaNames[yoga],
            Karana: karanaNumber,
            KaranaName: karanaName,
            Nakshatra: nakshatra,
            Vara: vara,
            VaraName: VedicNames.VaraNames[vara],
            SunriseUtc: sunriseUtc,
            SunsetUtc: sunsetUtc,
            IsAmavasai: tithi == 30,
            IsPournami: tithi == 15
        );
    }

    /// <summary>
    /// Maps a half-tithi index (0-59) to a Karana name.
    /// Karanas 1 and 58-60 are fixed; karanas 2-57 cycle through 7 moveable names.
    /// </summary>
    private static string GetKaranaName(int halfTithi)
    {
        // Half-tithi 0 = Kimstughna (fixed, 1st half of 1st Tithi)
        if (halfTithi == 0) return VedicNames.FixedKaranaNames[0]; // Kimstughna

        // Half-tithis 57, 58, 59 = Shakuni, Chatushpada, Naga (fixed)
        if (halfTithi == 57) return VedicNames.FixedKaranaNames[1]; // Shakuni
        if (halfTithi == 58) return VedicNames.FixedKaranaNames[2]; // Chatushpada
        if (halfTithi == 59) return VedicNames.FixedKaranaNames[3]; // Naga

        // Half-tithis 1-56: 56 half-tithis cycling through 7 moveable karanas (8 cycles)
        return VedicNames.MoveableKaranaNames[(halfTithi - 1) % 7];
    }

    private static int GetKaranaNumber(int halfTithi)
    {
        if (halfTithi == 0)  return 1;  // Kimstughna
        if (halfTithi == 57) return 8;  // Shakuni
        if (halfTithi == 58) return 9;  // Chatushpada
        if (halfTithi == 59) return 10; // Naga
        return (halfTithi - 1) % 7 + 2; // Moveable 2-8
    }
}
