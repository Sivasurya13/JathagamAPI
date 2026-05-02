using Jathagam.Domain.Enums;

namespace Jathagam.Services.Astrology.Constants;

/// <summary>
/// Sanskrit/English display names for Vedic astrology concepts.
/// Tamil names are resolved at presentation time via TranslationLabels.
/// </summary>
internal static class VedicNames
{
    internal static readonly string[] TithiNames =
    [
        "",                 // 0 (unused)
        "Prathama",         // 1
        "Dvitiya",          // 2
        "Tritiya",          // 3
        "Chaturthi",        // 4
        "Panchami",         // 5
        "Shashthi",         // 6
        "Saptami",          // 7
        "Ashtami",          // 8
        "Navami",           // 9
        "Dashami",          // 10
        "Ekadashi",         // 11
        "Dvadashi",         // 12
        "Trayodashi",       // 13
        "Chaturdashi",      // 14
        "Pournami",         // 15 (Shukla Paksha full moon)
        "Prathama",         // 16 (Krishna Paksha 1)
        "Dvitiya",          // 17
        "Tritiya",          // 18
        "Chaturthi",        // 19
        "Panchami",         // 20
        "Shashthi",         // 21
        "Saptami",          // 22
        "Ashtami",          // 23
        "Navami",           // 24
        "Dashami",          // 25
        "Ekadashi",         // 26
        "Dvadashi",         // 27
        "Trayodashi",       // 28
        "Chaturdashi",      // 29
        "Amavasai"          // 30
    ];

    internal static readonly string[] YogaNames =
    [
        "",              // 0 (unused)
        "Vishkambha",    // 1
        "Preeti",        // 2
        "Ayushman",      // 3
        "Saubhagya",     // 4
        "Shobhana",      // 5
        "Atiganda",      // 6
        "Sukarma",       // 7
        "Dhriti",        // 8
        "Shoola",        // 9
        "Ganda",         // 10
        "Vriddhi",       // 11
        "Dhruva",        // 12
        "Vyaghata",      // 13
        "Harshana",      // 14
        "Vajra",         // 15
        "Siddhi",        // 16
        "Vyatipata",     // 17
        "Variyan",       // 18
        "Parigha",       // 19
        "Shiva",         // 20
        "Siddha",        // 21
        "Sadhya",        // 22
        "Shubha",        // 23
        "Shukla",        // 24
        "Brahma",        // 25
        "Indra",         // 26
        "Vaidhrithi"     // 27
    ];

    /// <summary>
    /// 11 Karanas: 4 fixed + 7 moveable.
    /// Fixed: Kimstughna (0), Shakuni (57th half-tithi), Chatushpada (58th), Naga (59th).
    /// Moveable (0-6): Bava, Balava, Kaulava, Taitila, Garaja, Vanija, Vishti.
    /// </summary>
    internal static readonly string[] MoveableKaranaNames =
        ["Bava", "Balava", "Kaulava", "Taitila", "Garaja", "Vanija", "Vishti"];

    internal static readonly string[] FixedKaranaNames =
        ["Kimstughna", "Shakuni", "Chatushpada", "Naga"];

    /// <summary>
    /// Day of week names. Swiss Ephemeris swe_day_of_week returns 0=Monday … 6=Sunday.
    /// </summary>
    internal static readonly string[] VaraNames =
        ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"];

    internal static readonly Dictionary<Rasi, Graha> RasiLord = new()
    {
        [Rasi.Mesha]      = Graha.Mars,
        [Rasi.Rishabha]   = Graha.Venus,
        [Rasi.Mithuna]    = Graha.Mercury,
        [Rasi.Kataka]     = Graha.Moon,
        [Rasi.Simha]      = Graha.Sun,
        [Rasi.Kanya]      = Graha.Mercury,
        [Rasi.Tula]       = Graha.Venus,
        [Rasi.Vrishchika] = Graha.Mars,
        [Rasi.Dhanus]     = Graha.Jupiter,
        [Rasi.Makara]     = Graha.Saturn,
        [Rasi.Kumbha]     = Graha.Saturn,
        [Rasi.Meena]      = Graha.Jupiter
    };

    /// <summary>Exaltation Rasi for each Graha.</summary>
    internal static readonly Dictionary<Graha, Rasi> ExaltationRasi = new()
    {
        [Graha.Sun]     = Rasi.Mesha,
        [Graha.Moon]    = Rasi.Rishabha,
        [Graha.Mars]    = Rasi.Makara,
        [Graha.Mercury] = Rasi.Kanya,
        [Graha.Jupiter] = Rasi.Kataka,
        [Graha.Venus]   = Rasi.Meena,
        [Graha.Saturn]  = Rasi.Tula,
        [Graha.Rahu]    = Rasi.Rishabha,
        [Graha.Ketu]    = Rasi.Vrishchika
    };

    /// <summary>Debilitation Rasi for each Graha.</summary>
    internal static readonly Dictionary<Graha, Rasi> DebilitationRasi = new()
    {
        [Graha.Sun]     = Rasi.Tula,
        [Graha.Moon]    = Rasi.Vrishchika,
        [Graha.Mars]    = Rasi.Kataka,
        [Graha.Mercury] = Rasi.Meena,
        [Graha.Jupiter] = Rasi.Makara,
        [Graha.Venus]   = Rasi.Kanya,
        [Graha.Saturn]  = Rasi.Mesha,
        [Graha.Rahu]    = Rasi.Vrishchika,
        [Graha.Ketu]    = Rasi.Rishabha
    };

    /// <summary>Own signs (Swakshetra) for each Graha.</summary>
    internal static readonly Dictionary<Graha, Rasi[]> OwnSigns = new()
    {
        [Graha.Sun]     = [Rasi.Simha],
        [Graha.Moon]    = [Rasi.Kataka],
        [Graha.Mars]    = [Rasi.Mesha, Rasi.Vrishchika],
        [Graha.Mercury] = [Rasi.Mithuna, Rasi.Kanya],
        [Graha.Jupiter] = [Rasi.Dhanus, Rasi.Meena],
        [Graha.Venus]   = [Rasi.Rishabha, Rasi.Tula],
        [Graha.Saturn]  = [Rasi.Makara, Rasi.Kumbha],
        [Graha.Rahu]    = [Rasi.Kumbha],
        [Graha.Ketu]    = [Rasi.Vrishchika]
    };

    internal static string GrahaName(Graha g) => g.ToString();

    internal static bool IsInOwnSign(Graha graha, Rasi rasi)
        => OwnSigns.TryGetValue(graha, out var signs) && signs.Contains(rasi);

    internal static bool IsExalted(Graha graha, Rasi rasi)
        => ExaltationRasi.TryGetValue(graha, out var er) && er == rasi;

    internal static bool IsDebilitated(Graha graha, Rasi rasi)
        => DebilitationRasi.TryGetValue(graha, out var dr) && dr == rasi;

    internal static bool IsInKendra(int house)
        => house is 1 or 4 or 7 or 10;

    internal static bool IsInTrikona(int house)
        => house is 1 or 5 or 9;

    internal static bool IsInUpachaya(int house)
        => house is 3 or 6 or 10 or 11;

    // ── Tamil display names ──────────────────────────────────────────────────────

    /// <summary>Tamil names for all 27 Nakshatras, keyed by the Nakshatra enum.</summary>
    internal static readonly Dictionary<Nakshatra, string> NakshatraTamilNames = new()
    {
        [Nakshatra.Ashwini]          = "அஸ்வினி",
        [Nakshatra.Bharani]          = "பரணி",
        [Nakshatra.Krittika]         = "கார்த்திகை",
        [Nakshatra.Rohini]           = "ரோகிணி",
        [Nakshatra.Mrigashira]       = "மிருகசீரிஷம்",
        [Nakshatra.Ardra]            = "ஆர்த்ரா",
        [Nakshatra.Punarvasu]        = "புனர்வசு",
        [Nakshatra.Pushya]           = "பூசம்",
        [Nakshatra.Ashlesha]         = "ஆயில்யம்",
        [Nakshatra.Magha]            = "மகம்",
        [Nakshatra.PurvaPhalguni]    = "பூரம்",
        [Nakshatra.UttaraPhalguni]   = "உத்திரம்",
        [Nakshatra.Hasta]            = "ஹஸ்தம்",
        [Nakshatra.Chitra]           = "சித்திரை",
        [Nakshatra.Swati]            = "சுவாதி",
        [Nakshatra.Vishakha]         = "விசாகம்",
        [Nakshatra.Anuradha]         = "அனுஷம்",
        [Nakshatra.Jyeshtha]         = "கேட்டை",
        [Nakshatra.Mula]             = "மூலம்",
        [Nakshatra.PurvaAshadha]     = "பூராடம்",
        [Nakshatra.UttaraAshadha]    = "உத்திராடம்",
        [Nakshatra.Shravana]         = "திருவோணம்",
        [Nakshatra.Dhanishtha]       = "அவிட்டம்",
        [Nakshatra.Shatabhisha]      = "சதயம்",
        [Nakshatra.PurvaBhadrapada]  = "பூரட்டாதி",
        [Nakshatra.UttaraBhadrapada] = "உத்திரட்டாதி",
        [Nakshatra.Revati]           = "ரேவதி",
    };

    /// <summary>
    /// Tamil labels for pada (quarter) values 1–4.
    /// Index 0 is unused so pada values map directly: PadaTamilLabels[pada].
    /// </summary>
    internal static readonly string[] PadaTamilLabels =
        ["", "முதல் பாதம்", "இரண்டாம் பாதம்", "மூன்றாம் பாதம்", "நான்காம் பாதம்"];
}
