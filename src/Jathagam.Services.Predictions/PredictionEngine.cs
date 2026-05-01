using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Application.Interfaces;
using Jathagam.Domain.Enums;
using Jathagam.Services.Predictions.Rules;

namespace Jathagam.Services.Predictions;

/// <summary>
/// Rules-based prediction engine. Generates bilingual (Tamil / English) Vedic astrology
/// interpretations from a computed chart. Consumes <see cref="ChartCalculationResultDto"/>
/// and produces a <see cref="PredictionResultDto"/> with per-category narrative text.
/// </summary>
public class PredictionEngine : IPredictionEngine
{
    public Task<PredictionResultDto> GenerateAsync(
        ChartCalculationResultDto chart, string language, CancellationToken ct = default)
    {
        bool isTamil = language.StartsWith("ta", StringComparison.OrdinalIgnoreCase);

        var lagnaRasi  = chart.Lagna.Rasi;
        var moonPlanet = chart.PlanetaryPositions.FirstOrDefault(p => p.Graha == Graha.Moon);
        var moonRasi   = moonPlanet?.Rasi ?? lagnaRasi;

        // ── Personality ────────────────────────────────────────────────────────
        var personality = BuildPersonality(lagnaRasi, moonRasi, isTamil, chart);

        // ── Marriage ───────────────────────────────────────────────────────────
        // 7th house from Lagna
        var marriage = BuildMarriage(lagnaRasi, chart.PlanetaryPositions, isTamil);

        // ── Career ─────────────────────────────────────────────────────────────
        // 10th house from Lagna
        var career = BuildCareer(lagnaRasi, chart.PlanetaryPositions, isTamil);

        // ── Education (5th house) ──────────────────────────────────────────────
        var education = BuildEducation(lagnaRasi, chart.PlanetaryPositions, isTamil);

        // ── Wealth ─────────────────────────────────────────────────────────────
        var wealth = BuildWealth(lagnaRasi, chart.PlanetaryPositions, isTamil);

        // ── Health ─────────────────────────────────────────────────────────────
        var health = BuildHealth(lagnaRasi, chart.PlanetaryPositions, isTamil);

        // ── Spirituality (9th house) ───────────────────────────────────────────
        var spirituality = BuildSpirituality(lagnaRasi, chart.Yogas, isTamil);

        // ── Family (4th house) ─────────────────────────────────────────────────
        var family = BuildFamily(lagnaRasi, chart.PlanetaryPositions, isTamil);

        // ── Remedies from doshas ───────────────────────────────────────────────
        var remedies = BuildRemedies(chart.Doshas, isTamil);

        return Task.FromResult(new PredictionResultDto(
            personality, family, marriage, career,
            education, wealth, health, spirituality, remedies));
    }

    // ── Category builders ─────────────────────────────────────────────────────

    private static string BuildPersonality(
        Rasi lagna, Rasi moon, bool isTamil, ChartCalculationResultDto chart)
    {
        var sb = new System.Text.StringBuilder();

        // Lagna personality
        if (PredictionData.LagnaPersonality.TryGetValue(lagna, out var lagnaDesc))
        {
            sb.AppendLine(isTamil ? lagnaDesc.Ta : lagnaDesc.En);
        }

        // Moon sign emotional nature
        if (moon != lagna && PredictionData.LagnaPersonality.TryGetValue(moon, out var moonDesc))
        {
            var prefix = isTamil
                ? $"\nசந்திர ராசி ({moon}): "
                : $"\nMoon sign ({moon}) emotional nature: ";
            sb.Append(prefix);
            // Use first sentence of moon description for brevity
            var text = isTamil ? moonDesc.Ta : moonDesc.En;
            sb.AppendLine(text.Split('.')[0] + ".");
        }

        // Notable strength/weakness from yogas
        var presentYogas = chart.Yogas.Where(y => y.IsPresent).ToList();
        if (presentYogas.Count > 0)
        {
            var prefix = isTamil ? "\nசிறப்பு யோகங்கள்: " : "\nNotable Yogas: ";
            sb.Append(prefix);
            var names = presentYogas.Select(y =>
                PredictionData.YogaDescriptions.TryGetValue(y.Name, out var d)
                    ? (isTamil ? d.Ta.Split('—')[0].Trim() : d.En.Split('—')[0].Trim())
                    : y.Name);
            sb.AppendLine(string.Join(", ", names) + ".");
        }

        return sb.ToString().Trim();
    }

    private static string BuildMarriage(Rasi lagna, IReadOnlyList<PlanetPositionDto> planets, bool isTamil)
    {
        // 7th house rasi
        var sevenHouseRasi = GetHouseRasi(lagna, 7);
        var sb = new System.Text.StringBuilder();

        if (PredictionData.MarriagePredictions.TryGetValue(lagna, out var desc))
        {
            sb.AppendLine(isTamil ? desc.Ta : desc.En);
        }

        // Venus placement
        var venus = planets.FirstOrDefault(p => p.Graha == Graha.Venus);
        if (venus != null)
        {
            var vText = isTamil
                ? $"சுக்கிரன் {venus.House}-ஆம் பாவத்தில் இருக்கிறார் — "
                : $"Venus in house {venus.House} — ";
            vText += venus.House switch
            {
                1 => isTamil ? "நல்ல வாழ்க்கைத்துணை அமைவர்." : "brings an attractive, charming partner.",
                7 => isTamil ? "திருமண வாழ்வு மிகவும் இனிமையாக இருக்கும்." : "brings a very happy and loving marriage.",
                _ => isTamil ? "திருமண வாழ்வில் அழகு மற்றும் நல்லிணக்கம் உண்டு." : "adds beauty and harmony to married life.",
            };
            sb.AppendLine(vText);
        }

        return sb.ToString().Trim();
    }

    private static string BuildCareer(Rasi lagna, IReadOnlyList<PlanetPositionDto> planets, bool isTamil)
    {
        var sb = new System.Text.StringBuilder();

        if (PredictionData.CareerPredictions.TryGetValue(lagna, out var desc))
        {
            sb.AppendLine(isTamil ? desc.Ta : desc.En);
        }

        // Saturn placement
        var saturn = planets.FirstOrDefault(p => p.Graha == Graha.Saturn);
        if (saturn != null)
        {
            var sText = isTamil
                ? $"சனி {saturn.House}-ஆம் பாவத்தில் — "
                : $"Saturn in house {saturn.House} — ";
            sText += saturn.House switch
            {
                10 => isTamil ? "தொழில் வாழ்வில் ஒழுக்கம் மற்றும் நீண்ட உழைப்பு முக்கியம்." : "discipline and sustained effort are keys to professional success.",
                1  => isTamil ? "கடின உழைப்பு மற்றும் பொறுப்புணர்வு வாழ்க்கையை வடிவமைக்கும்." : "hard work and responsibility are defining life themes.",
                _  => isTamil ? "தொழில் வாழ்வில் பொறுமை தேவை." : "patience is needed in professional matters.",
            };
            sb.AppendLine(sText);
        }

        return sb.ToString().Trim();
    }

    private static string BuildEducation(Rasi lagna, IReadOnlyList<PlanetPositionDto> planets, bool isTamil)
    {
        var jupiter = planets.FirstOrDefault(p => p.Graha == Graha.Jupiter);
        var mercury = planets.FirstOrDefault(p => p.Graha == Graha.Mercury);
        var sb = new System.Text.StringBuilder();

        if (jupiter != null)
        {
            var text = isTamil
                ? $"குரு {jupiter.House}-ஆம் பாவத்தில் — "
                : $"Jupiter in house {jupiter.House} — ";
            text += (jupiter.House is 1 or 4 or 5 or 9)
                ? (isTamil ? "கல்வியில் மிகவும் சிறந்த வளர்ச்சி உண்டு." : "exceptional academic and intellectual growth is indicated.")
                : (isTamil ? "கல்வி வாழ்வில் நல்ல வளர்ச்சி உண்டு." : "good academic progress is indicated.");
            sb.AppendLine(text);
        }

        if (mercury != null)
        {
            var text = isTamil
                ? $"புதன் {mercury.House}-ஆம் பாவத்தில் — "
                : $"Mercury in house {mercury.House} — ";
            text += (mercury.House is 1 or 4 or 5 or 10)
                ? (isTamil ? "நுண்ணறிவும் சாமர்த்தியமும் உயர்கல்வியில் உதவும்." : "sharp intellect and aptitude strongly support higher education.")
                : (isTamil ? "கல்வியில் நடைமுறை அறிவு சிறப்பு." : "practical knowledge and skill are academic strengths.");
            sb.AppendLine(text);
        }

        if (sb.Length == 0)
        {
            return isTamil
                ? "கல்வி வாழ்வு நல்ல நிலையில் இருக்கும். கஷ்ட உழைப்பே வெற்றிக்கு வழி."
                : "Educational life will be satisfactory. Persistent effort is the key to academic achievement.";
        }

        return sb.ToString().Trim();
    }

    private static string BuildWealth(Rasi lagna, IReadOnlyList<PlanetPositionDto> planets, bool isTamil)
    {
        var sb = new System.Text.StringBuilder();

        if (PredictionData.WealthPredictions.TryGetValue(lagna, out var desc))
        {
            sb.AppendLine(isTamil ? desc.Ta : desc.En);
        }

        // Jupiter in 2nd or 11th is good for wealth
        var jupiter = planets.FirstOrDefault(p => p.Graha == Graha.Jupiter);
        if (jupiter?.House is 2 or 11)
        {
            var extra = isTamil
                ? "குரு 2/11-ஆம் பாவத்தில் — செல்வம் மற்றும் வருமானம் மேம்படும்."
                : "Jupiter in house 2/11 — wealth and income receive significant benefit from this placement.";
            sb.AppendLine(extra);
        }

        return sb.ToString().Trim();
    }

    private static string BuildHealth(Rasi lagna, IReadOnlyList<PlanetPositionDto> planets, bool isTamil)
    {
        var sb = new System.Text.StringBuilder();

        if (PredictionData.HealthPredictions.TryGetValue(lagna, out var desc))
        {
            sb.AppendLine(isTamil ? desc.Ta : desc.En);
        }

        // Mars in 6th is good for health resilience
        var mars = planets.FirstOrDefault(p => p.Graha == Graha.Mars);
        if (mars?.House == 6)
        {
            var extra = isTamil
                ? "செவ்வாய் 6-ஆம் பாவத்தில் — நோய் எதிர்ப்பு சக்தி நல்லதாக இருக்கும்."
                : "Mars in house 6 — strong disease resistance and recovery capacity is indicated.";
            sb.AppendLine(extra);
        }

        // Sun in 1st is good for vitality
        var sun = planets.FirstOrDefault(p => p.Graha == Graha.Sun);
        if (sun?.House == 1)
        {
            var extra = isTamil
                ? "சூரியன் லக்னத்தில் — உடல் ஆரோக்கியம் மற்றும் ஆற்றல் நல்லதாக இருக்கும்."
                : "Sun in Lagna — strong physical vitality and good overall health constitution.";
            sb.AppendLine(extra);
        }

        return sb.ToString().Trim();
    }

    private static string BuildSpirituality(Rasi lagna, IReadOnlyList<YogaDto> yogas, bool isTamil)
    {
        var sb = new System.Text.StringBuilder();

        // 9th house lord based on lagna
        var ninth = GetHouseRasi(lagna, 9);
        var ninthTa = ninth.ToString();

        if (isTamil)
        {
            sb.AppendLine($"உங்கள் 9-ஆம் பாவம் {ninthTa} ராசியில் அமைந்திருக்கிறது — " +
                "குருவின் ஆசியும் தகப்பனாரின் ஆசீர்வாதமும் வாழ்க்கையை வழிநடத்தும்.");
        }
        else
        {
            sb.AppendLine($"Your 9th house falls in {ninth} — " +
                "the blessings of a Guru and the influence of your father guide your spiritual path.");
        }

        // Hamsa yoga increases spirituality
        if (yogas.Any(y => y.IsPresent && y.Name.Contains("Hamsa")))
        {
            sb.AppendLine(isTamil
                ? "ஹம்ச யோகம் உள்ளதால் ஆன்மீக வழியில் உயர்வு உண்டாகும்."
                : "Hamsa Yoga is present — significant spiritual elevation and divine grace are indicated.");
        }

        return sb.ToString().Trim();
    }

    private static string BuildFamily(Rasi lagna, IReadOnlyList<PlanetPositionDto> planets, bool isTamil)
    {
        var moon = planets.FirstOrDefault(p => p.Graha == Graha.Moon);
        var sb = new System.Text.StringBuilder();

        if (isTamil)
        {
            sb.AppendLine("உங்கள் குடும்ப வாழ்வில் பாசமும் அன்பும் நிரம்பியிருக்கும்.");
        }
        else
        {
            sb.AppendLine("Your family life is characterised by warmth, affection, and strong bonds.");
        }

        if (moon != null)
        {
            var text = isTamil
                ? $"சந்திரன் {moon.House}-ஆம் பாவத்தில் — "
                : $"Moon in house {moon.House} — ";
            text += moon.House switch
            {
                4  => isTamil ? "தாய், மனைவி மூலம் சுகம் உண்டாகும். இல்லறம் இனிமையாக இருக்கும்." : "happiness through mother and home life; domestic bliss is strongly indicated.",
                1  => isTamil ? "உணர்வுகளை வெளிப்படுத்துவதில் சிறப்பு; குடும்பத்தினர் மதிப்பர்." : "emotional expressiveness; family members hold you in high regard.",
                7  => isTamil ? "மனைவி/கணவர் மூலம் குடும்பத்தில் மகிழ்ச்சி சேரும்." : "happiness enters the family through the spouse.",
                _  => isTamil ? "குடும்பத்துடன் நல்ல பிணைப்பு இருக்கும்." : "a positive emotional connection with family members.",
            };
            sb.AppendLine(text);
        }

        return sb.ToString().Trim();
    }

    private static List<string> BuildRemedies(IReadOnlyList<DoshaDto> doshas, bool isTamil)
    {
        var remedies = new List<string>();

        foreach (var dosha in doshas.Where(d => d.IsPresent))
        {
            if (PredictionData.DoshaRemedies.TryGetValue(dosha.Name, out var r))
            {
                remedies.Add(isTamil ? r.Ta : r.En);
            }
        }

        if (remedies.Count == 0)
        {
            remedies.Add(isTamil
                ? "கோள் நிலைகள் சாதகமாக உள்ளன. நவக்கிரக பூஜை மற்றும் தினசரி சந்தியாவந்தனம் செய்யுங்கள்."
                : "Planetary positions are generally favourable. Regular Navagraha Puja and daily prayers are recommended for continued wellbeing.");
        }

        return remedies;
    }

    // ── Utilities ─────────────────────────────────────────────────────────────

    private static Rasi GetHouseRasi(Rasi lagna, int house)
    {
        int lagnaIdx  = (int)lagna - 1;
        int houseIdx  = (lagnaIdx + house - 1) % 12;
        return (Rasi)(houseIdx + 1);
    }
}
