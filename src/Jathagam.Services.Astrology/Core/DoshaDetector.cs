using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Detects common Vedic Doshas.
///
/// Mangal Dosha  – Mars in houses 1,2,4,7,8,12 from Lagna, Moon, or Venus.
/// Kala Sarpa    – All 7 classic planets between Rahu and Ketu (same arc).
/// Guru Chandal  – Rahu or Ketu conjunct Jupiter (same house).
/// Pitru Dosha   – Sun in 9th house afflicted by Saturn or Rahu.
/// </summary>
internal static class DoshaDetector
{
    /// <param name="planets">Array indexed by (int)Graha containing (Rasi, House, IsRetrograde).</param>
    /// <param name="lagnaRasi">Ascendant Rasi (house 1).</param>
    internal static IReadOnlyList<DoshaDto> Detect(
        (Rasi Rasi, int House, bool IsRetrograde)[] planets, Rasi lagnaRasi)
    {
        return
        [
            DetectMangalDosha(planets),
            DetectKalaSarpa(planets),
            DetectGuruChandal(planets),
            DetectPitruDosha(planets)
        ];
    }

    // --- Mangal Dosha (Chevvai Dosham) ---
    private static DoshaDto DetectMangalDosha((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // Mars in houses 1, 2, 4, 7, 8, or 12 from Lagna
        int[] doshaHouses = [1, 2, 4, 7, 8, 12];
        int marsHouse = p[(int)Graha.Mars].House;
        bool fromLagna = doshaHouses.Contains(marsHouse);

        // Check from Moon
        int moonHouse = p[(int)Graha.Moon].House;
        int marsFromMoon = ((marsHouse - moonHouse + 12) % 12) + 1;
        bool fromMoon = doshaHouses.Contains(marsFromMoon);

        // Check from Venus
        int venusHouse = p[(int)Graha.Venus].House;
        int marsFromVenus = ((marsHouse - venusHouse + 12) % 12) + 1;
        bool fromVenus = doshaHouses.Contains(marsFromVenus);

        bool hasDosha = fromLagna || fromMoon || fromVenus;

        // Severity: how many references have the dosha (max 3)
        int count = (fromLagna ? 1 : 0) + (fromMoon ? 1 : 0) + (fromVenus ? 1 : 0);
        int severity = hasDosha ? Math.Min(count * 33, 99) : 0;

        // Partial cancellation: Mars in own sign or exalted
        if (hasDosha && (VedicNames.IsInOwnSign(Graha.Mars, p[(int)Graha.Mars].Rasi)
                        || VedicNames.IsExalted(Graha.Mars, p[(int)Graha.Mars].Rasi)))
            severity = (int)(severity * 0.6);

        return new DoshaDto("Mangal Dosha", hasDosha, severity, "dosha.mangal");
    }

    // --- Kala Sarpa Dosha ---
    private static DoshaDto DetectKalaSarpa((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // All 7 classic planets (Sun, Moon, Mars, Mercury, Jupiter, Venus, Saturn)
        // must lie within the 180° arc from Rahu to Ketu (going in the natural zodiac direction).
        double rahuLong = GetLongitudeFromHouse(p, Graha.Rahu);
        double ketuLong = (rahuLong + 180.0) % 360.0;

        // The arc from Rahu to Ketu going forward (Rahu → ... → Ketu)
        bool allBetween = true;
        foreach (Graha g in new[] { Graha.Sun, Graha.Moon, Graha.Mars, Graha.Mercury,
                                    Graha.Jupiter, Graha.Venus, Graha.Saturn })
        {
            double pLong = GetLongitudeFromHouse(p, g);
            if (!IsInArc(pLong, rahuLong, ketuLong))
            {
                allBetween = false;
                break;
            }
        }

        int severity = allBetween ? 80 : 0;
        return new DoshaDto("Kala Sarpa Dosha", allBetween, severity, "dosha.kala_sarpa");
    }

    /// <summary>Returns true if <paramref name="lon"/> lies in the arc from <paramref name="start"/> to <paramref name="end"/> going clockwise.</summary>
    private static bool IsInArc(double lon, double start, double end)
    {
        // Normalize to start as origin
        double rel = (lon - start + 360.0) % 360.0;
        double arcLen = (end - start + 360.0) % 360.0;
        return rel > 0 && rel < arcLen;
    }

    /// <summary>Approximate longitude from house number (midpoint of house Rasi).</summary>
    private static double GetLongitudeFromHouse(
        (Rasi Rasi, int House, bool IsRetrograde)[] p, Graha g)
        => ((int)p[(int)g].Rasi - 1) * 30.0 + 15.0; // midpoint of Rasi

    // --- Guru Chandal Yoga ---
    private static DoshaDto DetectGuruChandal((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        int jupHouse = p[(int)Graha.Jupiter].House;
        int rahuHouse = p[(int)Graha.Rahu].House;
        int ketuHouse = p[(int)Graha.Ketu].House;

        bool withRahu = jupHouse == rahuHouse;
        bool withKetu = jupHouse == ketuHouse;
        bool hasDosha = withRahu || withKetu;

        // Mitigated if Jupiter is exalted or in own sign
        int severity = hasDosha ? 70 : 0;
        if (hasDosha && (VedicNames.IsExalted(Graha.Jupiter, p[(int)Graha.Jupiter].Rasi)
                        || VedicNames.IsInOwnSign(Graha.Jupiter, p[(int)Graha.Jupiter].Rasi)))
            severity = (int)(severity * 0.7);

        return new DoshaDto("Guru Chandal Dosha", hasDosha, severity, "dosha.guru_chandal");
    }

    // --- Pitru Dosha ---
    private static DoshaDto DetectPitruDosha((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // Sun in 9th house AND aspected/conjunct by Saturn or Rahu
        int sunHouse = p[(int)Graha.Sun].House;
        int saturnHouse = p[(int)Graha.Saturn].House;
        int rahuHouse = p[(int)Graha.Rahu].House;

        bool sunIn9 = sunHouse == 9;

        // Saturn aspects 3rd, 7th, 10th from its position
        bool saturnAspectsSun = sunHouse == ((saturnHouse + 2) % 12 + 1)
                             || sunHouse == ((saturnHouse + 6) % 12 + 1)
                             || sunHouse == ((saturnHouse + 9) % 12 + 1)
                             || sunHouse == saturnHouse; // conjunction

        // Rahu's conjunction or 7th aspect
        bool rahuAffectsSun = sunHouse == rahuHouse
                           || sunHouse == (rahuHouse % 12 + 1 + 5) % 12 + 1; // rough 7th

        bool hasDosha = sunIn9 && (saturnAspectsSun || rahuAffectsSun);
        int severity = hasDosha ? 65 : 0;

        return new DoshaDto("Pitru Dosha", hasDosha, severity, "dosha.pitru");
    }
}
