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

    /// <summary>Tamil names for all 12 Rasis.</summary>
    internal static readonly Dictionary<Rasi, string> RasiTamilNames = new()
    {
        [Rasi.Mesha]      = "மேஷம்",
        [Rasi.Rishabha]   = "ரிஷபம்",
        [Rasi.Mithuna]    = "மிதுனம்",
        [Rasi.Kataka]     = "கடகம்",
        [Rasi.Simha]      = "சிம்மம்",
        [Rasi.Kanya]      = "கன்னி",
        [Rasi.Tula]       = "துலாம்",
        [Rasi.Vrishchika] = "விருச்சிகம்",
        [Rasi.Dhanus]     = "தனுசு",
        [Rasi.Makara]     = "மகரம்",
        [Rasi.Kumbha]     = "கும்பம்",
        [Rasi.Meena]      = "மீனம்",
    };

    /// <summary>Tamil names for all 9 Grahas plus Lagna.</summary>
    internal static readonly Dictionary<Graha, string> GrahaTamilNames = new()
    {
        [Graha.Sun]     = "சூரியன்",
        [Graha.Moon]    = "சந்திரன்",
        [Graha.Mars]    = "செவ்வாய்",
        [Graha.Mercury] = "புதன்",
        [Graha.Jupiter] = "குரு",
        [Graha.Venus]   = "சுக்கிரன்",
        [Graha.Saturn]  = "சனி",
        [Graha.Rahu]    = "ராகு",
        [Graha.Ketu]    = "கேது",
        [Graha.Lagna]   = "லக்னம்",
    };

    /// <summary>
    /// Chaldean/Vedic planet numbers used in numerology.
    /// Lagna does not have a number — its lord's number is used instead.
    /// </summary>
    internal static readonly Dictionary<Graha, int> PlanetNumbers = new()
    {
        [Graha.Sun]     = 1,
        [Graha.Moon]    = 2,
        [Graha.Jupiter] = 3,
        [Graha.Rahu]    = 4,
        [Graha.Mercury] = 5,
        [Graha.Venus]   = 6,
        [Graha.Ketu]    = 7,
        [Graha.Saturn]  = 8,
        [Graha.Mars]    = 9,
    };

    /// <summary>
    /// Directional strength (Digbala) mapping: planet → primary compass direction.
    /// Used for Vastu entrance-direction recommendation.
    /// </summary>
    internal static readonly Dictionary<Graha, string> PlanetDirection = new()
    {
        [Graha.Sun]     = "East",
        [Graha.Moon]    = "North-West",
        [Graha.Mars]    = "South",
        [Graha.Mercury] = "North",
        [Graha.Jupiter] = "North-East",
        [Graha.Venus]   = "South-East",
        [Graha.Saturn]  = "West",
        [Graha.Rahu]    = "South-West",
        [Graha.Ketu]    = "North-East",
    };

    internal static readonly Dictionary<string, string> DirectionTamil = new()
    {
        ["East"]       = "கிழக்கு",
        ["West"]       = "மேற்கு",
        ["North"]      = "வடக்கு",
        ["South"]      = "தெற்கு",
        ["North-East"] = "வடகிழக்கு",
        ["North-West"] = "வடமேற்கு",
        ["South-East"] = "தென்கிழக்கு",
        ["South-West"] = "தென்மேற்கு",
    };

    /// <summary>Primary lucky colors associated with each planet.</summary>
    internal static readonly Dictionary<Graha, string[]> PlanetColors = new()
    {
        [Graha.Sun]     = ["Saffron", "Orange", "Copper"],
        [Graha.Moon]    = ["White", "Silver", "Cream"],
        [Graha.Mars]    = ["Red", "Pink", "Coral"],
        [Graha.Mercury] = ["Green", "Light Green", "Gray"],
        [Graha.Jupiter] = ["Yellow", "Gold", "Cream"],
        [Graha.Venus]   = ["White", "Green", "Light Blue"],
        [Graha.Saturn]  = ["Black", "Blue", "Dark Purple"],
        [Graha.Rahu]    = ["Smoke Gray", "Black", "Indigo"],
        [Graha.Ketu]    = ["Mixed", "Ash", "Beige"],
    };

    internal static readonly Dictionary<Graha, string[]> PlanetColorsTamil = new()
    {
        [Graha.Sun]     = ["குங்குமம்", "ஆரஞ்சு", "செம்பு"],
        [Graha.Moon]    = ["வெள்ளை", "வெள்ளி", "கிரீம்"],
        [Graha.Mars]    = ["சிவப்பு", "இளஞ்சிவப்பு", "பவளம்"],
        [Graha.Mercury] = ["பச்சை", "இளம் பச்சை", "சாம்பல்"],
        [Graha.Jupiter] = ["மஞ்சள்", "தங்கம்", "கிரீம்"],
        [Graha.Venus]   = ["வெள்ளை", "பச்சை", "இளம் நீலம்"],
        [Graha.Saturn]  = ["கருப்பு", "நீலம்", "ஊதா"],
        [Graha.Rahu]    = ["புகை சாம்பல்", "கருப்பு", "கடும் நீலம்"],
        [Graha.Ketu]    = ["கலர்கலர்", "சாம்பல்", "வெண்மை"],
    };

    /// <summary>Kula Deivam (family deity) suggestion based on Lagna Rasi.</summary>
    internal static readonly Dictionary<Rasi, string> RasiDeity = new()
    {
        [Rasi.Mesha]      = "Murugan",
        [Rasi.Rishabha]   = "Lakshmi",
        [Rasi.Mithuna]    = "Vishnu",
        [Rasi.Kataka]     = "Parvathi",
        [Rasi.Simha]      = "Murugan",
        [Rasi.Kanya]      = "Saraswathi",
        [Rasi.Tula]       = "Vishnu",
        [Rasi.Vrishchika] = "Kali",
        [Rasi.Dhanus]     = "Dakshinamurthy",
        [Rasi.Makara]     = "Murugan",
        [Rasi.Kumbha]     = "Vishnu",
        [Rasi.Meena]      = "Lakshmi",
    };

    internal static readonly Dictionary<Rasi, string> RasiDeityTamil = new()
    {
        [Rasi.Mesha]      = "முருகன்",
        [Rasi.Rishabha]   = "லக்ஷ்மி",
        [Rasi.Mithuna]    = "விஷ்ணு",
        [Rasi.Kataka]     = "பார்வதி",
        [Rasi.Simha]      = "முருகன்",
        [Rasi.Kanya]      = "சரஸ்வதி",
        [Rasi.Tula]       = "விஷ்ணு",
        [Rasi.Vrishchika] = "காளி",
        [Rasi.Dhanus]     = "தக்ஷிணாமூர்த்தி",
        [Rasi.Makara]     = "முருகன்",
        [Rasi.Kumbha]     = "விஷ்ணு",
        [Rasi.Meena]      = "லக்ஷ்மி",
    };

    /// <summary>
    /// Lucky Tamil months associated with each planet's rulership.
    /// Month names in English transliteration of Tamil months.
    /// </summary>
    internal static readonly Dictionary<Graha, string[]> PlanetLuckyMonths = new()
    {
        [Graha.Sun]     = ["Thai", "Maasi", "Panguni"],
        [Graha.Moon]    = ["Aadi", "Avani", "Purattasi"],
        [Graha.Mars]    = ["Vaikasi", "Aani", "Karthigai"],
        [Graha.Mercury] = ["Purattasi", "Aippasi", "Chittirai"],
        [Graha.Jupiter] = ["Margazhi", "Thai", "Panguni"],
        [Graha.Venus]   = ["Panguni", "Chittirai", "Vaikasi"],
        [Graha.Saturn]  = ["Avani", "Purattasi", "Karthigai"],
        [Graha.Rahu]    = ["Aadi", "Purattasi", "Margazhi"],
        [Graha.Ketu]    = ["Margazhi", "Thai", "Aadi"],
    };

    internal static readonly Dictionary<Graha, string[]> PlanetLuckyMonthsTamil = new()
    {
        [Graha.Sun]     = ["தை", "மாசி", "பங்குனி"],
        [Graha.Moon]    = ["ஆடி", "ஆவணி", "புரட்டாசி"],
        [Graha.Mars]    = ["வைகாசி", "ஆனி", "கார்த்திகை"],
        [Graha.Mercury] = ["புரட்டாசி", "ஐப்பசி", "சித்திரை"],
        [Graha.Jupiter] = ["மார்கழி", "தை", "பங்குனி"],
        [Graha.Venus]   = ["பங்குனி", "சித்திரை", "வைகாசி"],
        [Graha.Saturn]  = ["ஆவணி", "புரட்டாசி", "கார்த்திகை"],
        [Graha.Rahu]    = ["ஆடி", "புரட்டாசி", "மார்கழி"],
        [Graha.Ketu]    = ["மார்கழி", "தை", "ஆடி"],
    };
}
