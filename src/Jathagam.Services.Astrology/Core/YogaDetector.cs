using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Constants;

namespace Jathagam.Services.Astrology.Core;

/// <summary>
/// Detects the presence and strength of key Vedic Yogas.
/// Each yoga returns a <see cref="YogaDto"/> with IsPresent and Strength (0-100).
/// Strength is estimated from the quality of the participating planets.
/// </summary>
internal static class YogaDetector
{
    /// <param name="planets">Array indexed by (int)Graha containing (Rasi, House, IsRetrograde).</param>
    /// <param name="lagnaRasi">Ascendant Rasi.</param>
    internal static IReadOnlyList<YogaDto> Detect(
        (Rasi Rasi, int House, bool IsRetrograde)[] planets, Rasi lagnaRasi)
    {
        return
        [
            DetectGajakesari(planets),
            DetectBudhaditya(planets),
            DetectChandraMangal(planets),
            DetectKemadruma(planets),
            DetectHamsa(planets),
            DetectMalavya(planets),
            DetectRuchaka(planets),
            DetectBhadra(planets),
            DetectSasa(planets),
            DetectParivartana(planets),
            DetectSunaphaDuradhara(planets)
        ];
    }

    // --- Individual Yoga Detectors ---

    private static YogaDto DetectGajakesari((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // Jupiter in a kendra (1,4,7,10) from Moon
        int moonHouse = p[(int)Graha.Moon].House;
        int jupiterHouse = p[(int)Graha.Jupiter].House;
        int diff = Math.Abs(jupiterHouse - moonHouse);
        bool inKendra = diff is 0 or 3 or 6 or 9;

        // Stronger if Jupiter is exalted or in own sign
        int strength = 0;
        if (inKendra)
        {
            strength = 60;
            if (VedicNames.IsExalted(Graha.Jupiter, p[(int)Graha.Jupiter].Rasi)) strength = 90;
            else if (VedicNames.IsInOwnSign(Graha.Jupiter, p[(int)Graha.Jupiter].Rasi)) strength = 80;
        }

        return new YogaDto("Gajakesari", inKendra, "yoga.gajakesari", strength);
    }

    private static YogaDto DetectBudhaditya((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // Sun and Mercury in the same house
        bool same = p[(int)Graha.Sun].House == p[(int)Graha.Mercury].House;
        int strength = 0;
        if (same)
        {
            strength = 65;
            if (VedicNames.IsInOwnSign(Graha.Mercury, p[(int)Graha.Mercury].Rasi)) strength = 85;
        }
        return new YogaDto("Budhaditya", same, "yoga.budhaditya", strength);
    }

    private static YogaDto DetectChandraMangal((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        bool same = p[(int)Graha.Moon].House == p[(int)Graha.Mars].House;
        int strength = same ? 55 : 0;
        return new YogaDto("Chandra-Mangal", same, "yoga.chandra_mangal", strength);
    }

    private static YogaDto DetectKemadruma((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // No planets (except Sun, Rahu, Ketu) in 2nd or 12th from Moon
        int moonHouse = p[(int)Graha.Moon].House;
        int house2 = moonHouse % 12 + 1;
        int house12 = (moonHouse - 2 + 12) % 12 + 1;

        bool hasNeighbour = false;
        foreach (Graha g in new[] { Graha.Mars, Graha.Mercury, Graha.Jupiter, Graha.Venus, Graha.Saturn })
        {
            int h = p[(int)g].House;
            if (h == house2 || h == house12) { hasNeighbour = true; break; }
        }

        bool isPresent = !hasNeighbour;
        int strength = isPresent ? 70 : 0;
        return new YogaDto("Kemadruma", isPresent, "yoga.kemadruma", strength);
    }

    // Pancha Mahapurusha Yogas — planet in own/exaltation sign in a kendra
    private static YogaDto DetectPanchaMahapurusha(
        (Rasi Rasi, int House, bool IsRetrograde)[] p, Graha g, string name, string key)
    {
        bool inKendra = VedicNames.IsInKendra(p[(int)g].House);
        bool qualified = inKendra &&
                         (VedicNames.IsInOwnSign(g, p[(int)g].Rasi) ||
                          VedicNames.IsExalted(g, p[(int)g].Rasi));
        int strength = 0;
        if (qualified)
        {
            strength = VedicNames.IsExalted(g, p[(int)g].Rasi) ? 95 : 80;
            if (p[(int)g].IsRetrograde) strength = (int)(strength * 0.85);
        }
        return new YogaDto(name, qualified, key, strength);
    }

    private static YogaDto DetectHamsa((Rasi Rasi, int House, bool IsRetrograde)[] p)
        => DetectPanchaMahapurusha(p, Graha.Jupiter, "Hamsa", "yoga.hamsa");

    private static YogaDto DetectMalavya((Rasi Rasi, int House, bool IsRetrograde)[] p)
        => DetectPanchaMahapurusha(p, Graha.Venus, "Malavya", "yoga.malavya");

    private static YogaDto DetectRuchaka((Rasi Rasi, int House, bool IsRetrograde)[] p)
        => DetectPanchaMahapurusha(p, Graha.Mars, "Ruchaka", "yoga.ruchaka");

    private static YogaDto DetectBhadra((Rasi Rasi, int House, bool IsRetrograde)[] p)
        => DetectPanchaMahapurusha(p, Graha.Mercury, "Bhadra", "yoga.bhadra");

    private static YogaDto DetectSasa((Rasi Rasi, int House, bool IsRetrograde)[] p)
        => DetectPanchaMahapurusha(p, Graha.Saturn, "Sasa", "yoga.sasa");

    private static YogaDto DetectParivartana((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // Parivartana: two planets each in the other's own sign
        bool found = false;
        var grahas = new[] { Graha.Sun, Graha.Moon, Graha.Mars, Graha.Mercury,
                             Graha.Jupiter, Graha.Venus, Graha.Saturn };

        foreach (var g1 in grahas)
        {
            foreach (var g2 in grahas)
            {
                if (g1 >= g2) continue;
                var rasi1 = p[(int)g1].Rasi;
                var rasi2 = p[(int)g2].Rasi;
                // g1 is in g2's sign AND g2 is in g1's sign
                if (VedicNames.OwnSigns.TryGetValue(g2, out var g2Signs) && g2Signs.Contains(rasi1) &&
                    VedicNames.OwnSigns.TryGetValue(g1, out var g1Signs) && g1Signs.Contains(rasi2))
                {
                    found = true;
                    break;
                }
            }
            if (found) break;
        }

        return new YogaDto("Parivartana", found, "yoga.parivartana", found ? 75 : 0);
    }

    private static YogaDto DetectSunaphaDuradhara((Rasi Rasi, int House, bool IsRetrograde)[] p)
    {
        // Duradhara: planets in both 2nd and 12th from Moon (prosperity yoga)
        int moonHouse = p[(int)Graha.Moon].House;
        int house2 = moonHouse % 12 + 1;
        int house12 = (moonHouse - 2 + 12) % 12 + 1;

        bool has2nd = false, has12th = false;
        foreach (Graha g in new[] { Graha.Mars, Graha.Mercury, Graha.Jupiter, Graha.Venus, Graha.Saturn })
        {
            int h = p[(int)g].House;
            if (h == house2)  has2nd  = true;
            if (h == house12) has12th = true;
        }

        bool duradhara = has2nd && has12th;
        return new YogaDto("Duradhara", duradhara, "yoga.duradhara", duradhara ? 70 : 0);
    }
}
