using Jathagam.Domain.Enums;

namespace Jathagam.Services.Predictions.Rules;

/// <summary>
/// Static ruleset: bilingual (Tamil + English) prediction text for each Rasi in each life area.
/// Keyed by (Rasi, language).
/// </summary>
internal static class PredictionData
{
    // ── Personality (Lagna / Moon) ────────────────────────────────────────────

    internal static readonly Dictionary<Rasi, (string Ta, string En)> LagnaPersonality = new()
    {
        [Rasi.Mesha] = (
            "மேஷ லக்னத்தினர் துடிப்பான, தைரியமான மற்றும் முன்னோக்கி நடக்கும் இயல்பு கொண்டவர்கள். " +
            "உங்களுக்கு தலைமைத்துவ குணம் இயற்கையாகவே அமைந்திருக்கும். சவால்களை எதிர்கொள்வதில் " +
            "உங்களுக்கு எந்த பயமும் இருக்காது. சில நேரங்களில் அவசரமாக முடிவெடுக்கும் இயல்பை " +
            "கட்டுப்படுத்திக் கொள்ள வேண்டும்.",
            "Mesha (Aries) Lagna natives are dynamic, courageous, and pioneering by nature. " +
            "Leadership comes naturally to you, and you face challenges without fear. " +
            "You may be impulsive at times — tempering this tendency will bring greater success."
        ),
        [Rasi.Rishabha] = (
            "ரிஷப லக்னத்தினர் நிலையான, பொறுமையான மற்றும் நடைமுறைவாதிகள். " +
            "உங்களுக்கு அழகியல் உணர்வும் கலைத்திறனும் மிகுந்திருக்கும். " +
            "பொருளாதார விஷயங்களில் கவனமாக இருப்பீர்கள். விட்டுக்கொடுக்காத குணம் சில சமயம் " +
            "பிரச்சினை ஆகலாம்.",
            "Rishabha (Taurus) Lagna natives are stable, patient, and practical. " +
            "You possess a refined aesthetic sense and artistic talent. " +
            "You are careful with finances, though your stubborn streak can sometimes create friction."
        ),
        [Rasi.Mithuna] = (
            "மிதுன லக்னத்தினர் புத்திசாலிகள், சாமர்த்தியமானவர்கள் மற்றும் தகவல் தொடர்பில் " +
            "சிறந்தவர்கள். பல திறமைகள் உங்களிடம் இருக்கும். மாற்றங்களை விரும்புவீர்கள். " +
            "ஒரே நேரத்தில் பல விஷயங்களில் கவனம் செலுத்துவதால் ஒரு திசையில் கவனம் திரட்டுவது " +
            "அவசியம்.",
            "Mithuna (Gemini) Lagna natives are intelligent, witty, and excellent communicators. " +
            "You are multi-talented and embrace change. However, scattered focus across many pursuits " +
            "can dilute your effectiveness — channelling your energy is key."
        ),
        [Rasi.Kataka] = (
            "கடக லக்னத்தினர் உணர்ச்சிப்பூர்வமானவர்கள், பரிவுள்ளவர்கள் மற்றும் " +
            "குடும்பத்தை மிகவும் நேசிப்பவர்கள். உங்களுக்கு உள்ளுணர்வு மிகுந்திருக்கும். " +
            "மனநிலை மாறுபாடு சில நேரங்களில் உங்களை பாதிக்கலாம். உணர்ச்சிகளை சமநிலைப்படுத்துவது " +
            "முக்கியம்.",
            "Kataka (Cancer) Lagna natives are emotional, nurturing, and deeply family-oriented. " +
            "Your intuition is a great asset. Mood swings can affect your decisions — " +
            "learning emotional balance will greatly enhance your life."
        ),
        [Rasi.Simha] = (
            "சிம்ம லக்னத்தினர் உத்தமர்கள், தன்னம்பிக்கை உள்ளவர்கள் மற்றும் கொடையாளிகள். " +
            "தலைமைப் பண்பு இயற்கையாகவே இருக்கும். மரியாதையை விரும்புவீர்கள். " +
            "அகங்காரத்தை கட்டுப்படுத்தினால் வாழ்க்கையில் மேலும் உயர்வீர்கள்.",
            "Simha (Leo) Lagna natives are noble, self-confident, and generous. " +
            "Natural leadership and dignity mark your character. " +
            "Controlling pride and ego will help you achieve even greater heights."
        ),
        [Rasi.Kanya] = (
            "கன்னி லக்னத்தினர் பகுப்பாய்வு திறன் கொண்டவர்கள், சேவை மனப்பான்மை உள்ளவர்கள் " +
            "மற்றும் விவரங்களில் கவனமுள்ளவர்கள். உங்களுக்கு நடைமுறை அறிவு சிறப்பாக இருக்கும். " +
            "அதிக தேவையான முழுமை தேடல் சில சமயம் கவலையை ஏற்படுத்தலாம்.",
            "Kanya (Virgo) Lagna natives are analytical, service-minded, and detail-oriented. " +
            "Your practical intelligence is a great strength. " +
            "Excessive perfectionism can sometimes cause unnecessary anxiety — learning to accept " +
            "imperfection is valuable."
        ),
        [Rasi.Tula] = (
            "துலா லக்னத்தினர் சமன்பாடு தேடுபவர்கள், அழகியல் உணர்வு மிக்கவர்கள் மற்றும் " +
            "சமூகத்துடன் இணங்கி வாழ்பவர்கள். நேர்மையும் நீதியும் உங்களுக்கு முக்கியம். " +
            "சில சமயம் முடிவெடுக்க தாமதிப்பது இருக்கலாம்.",
            "Tula (Libra) Lagna natives seek balance, beauty, and social harmony. " +
            "Justice and fairness are core to your character. " +
            "Indecisiveness can be a challenge — trusting your judgment more will benefit you."
        ),
        [Rasi.Vrishchika] = (
            "விருச்சிக லக்னத்தினர் ஆழமான, தீவிரமான மற்றும் உறுதியான குணம் கொண்டவர்கள். " +
            "உங்களுக்கு ரகசியங்களை கண்டுபிடிக்கும் திறன் இருக்கும். " +
            "மறுமலர்ச்சி உங்கள் வாழ்க்கையின் சிறப்பம்சம். கோபத்தை கட்டுப்படுத்துவது நலம்.",
            "Vrishchika (Scorpio) Lagna natives are deep, intense, and determined. " +
            "You have penetrating insight and a gift for uncovering truth. " +
            "Transformation is a recurring theme in your life. Managing anger is important."
        ),
        [Rasi.Dhanus] = (
            "தனுசு லக்னத்தினர் நம்பிக்கையானவர்கள், தத்துவ சிந்தனையாளர்கள் மற்றும் " +
            "சுதந்திரப் போக்குள்ளவர்கள். அறிவு தேடுவதில் உங்களுக்கு ஆர்வம் அதிகம் இருக்கும். " +
            "உண்மையை நேரடியாக சொல்வீர்கள். வரம்பை மீறும் போக்கை கட்டுப்படுத்துங்கள்.",
            "Dhanus (Sagittarius) Lagna natives are optimistic, philosophical, and freedom-loving. " +
            "You have an insatiable thirst for knowledge and wisdom. " +
            "You speak truth directly — learning tact alongside honesty will serve you well."
        ),
        [Rasi.Makara] = (
            "மகர லக்னத்தினர் ஒழுங்கானவர்கள், லட்சியமுள்ளவர்கள் மற்றும் பொறுமையானவர்கள். " +
            "கடின உழைப்பினால் மெல்ல உயர்வீர்கள். பொறுப்புணர்வு மிக்கவர்கள். " +
            "சில சமயம் அதிக கடுமையாக இருப்பதை தவிர்க்கவும்.",
            "Makara (Capricorn) Lagna natives are disciplined, ambitious, and patient. " +
            "You rise steadily through hard work and responsibility. " +
            "Guard against being overly rigid — some flexibility will bring greater happiness."
        ),
        [Rasi.Kumbha] = (
            "கும்ப லக்னத்தினர் புதுமையானவர்கள், மனித நேயமுள்ளவர்கள் மற்றும் சுதந்திர " +
            "சிந்தனையாளர்கள். சமுதாயத்திற்கு பயன்படும் செயல்களில் ஈடுபாடு இருக்கும். " +
            "நட்பு உறவுகளை மிகவும் மதிப்பீர்கள். தனிமையை ஒரு வலிமையாக பயன்படுத்துங்கள்.",
            "Kumbha (Aquarius) Lagna natives are innovative, humanitarian, and independent thinkers. " +
            "You are drawn to causes that benefit society at large. " +
            "Friendships are deeply valued. Harness your natural solitude as a source of strength."
        ),
        [Rasi.Meena] = (
            "மீன லக்னத்தினர் ஆன்மீக சிந்தனையுள்ளவர்கள், இரக்கமுள்ளவர்கள் மற்றும் " +
            "கலை உணர்வு மிக்கவர்கள். கனவு காண்பதும் கற்பனை செய்வதும் உங்கள் இயல்பு. " +
            "நடைமுறை வாழ்க்கையில் கவனம் செலுத்துவது முக்கியம்.",
            "Meena (Pisces) Lagna natives are spiritual, compassionate, and artistically gifted. " +
            "You dream and imagine with great depth. " +
            "Staying grounded in practical realities is an important counterbalance to your visionary nature."
        ),
    };

    // ── Marriage (7th house) ──────────────────────────────────────────────────

    internal static readonly Dictionary<Rasi, (string Ta, string En)> MarriagePredictions = new()
    {
        [Rasi.Mesha]      = ("திருமண வாழ்க்கையில் துடிப்பான துணைவர் கிட்டுவர். உறவில் சுதந்திரம் முக்கியம்.", "A dynamic and energetic partner awaits. Independence within the relationship is essential for harmony."),
        [Rasi.Rishabha]   = ("நிலையான மற்றும் பொருளாதாரத்தில் நிபுணமான துணைவர் உண்டு. இல்லற வாழ்வு சீரான ஆகும்.", "A stable, materially secure partner is indicated. Married life tends to be steady and comfortable."),
        [Rasi.Mithuna]    = ("புத்திசாலியான மற்றும் தகவல் தொடர்பில் சிறந்த துணைவர் கிட்டுவர்.", "An intellectually stimulating and communicative partner is indicated. Mental compatibility is vital."),
        [Rasi.Kataka]     = ("அன்பான, குடும்பம் நேசிக்கும் துணைவர் அமைவர். உணர்ச்சிப் பிணைப்பு வலுவாக இருக்கும்.", "A loving, family-oriented partner is indicated. Emotional bonding will be strong."),
        [Rasi.Simha]      = ("கவுரவமான மற்றும் பொருளாதாரத்தில் வலிமையான துணைவர் அமைவர்.", "A dignified and financially strong partner is indicated. Mutual respect is the cornerstone."),
        [Rasi.Kanya]      = ("விவரமான மற்றும் உழைப்பாளியான துணைவர் கிட்டுவர். நடைமுறை திறன் இருவரிடமும் நன்கிருக்கும்.", "A discerning, hardworking partner is indicated. Both partners tend to be practically capable."),
        [Rasi.Tula]       = ("அழகான மற்றும் கலைத்திறன் உள்ள துணைவர் அமைவர். திருமண வாழ்வு இனிமையாக இருக்கும்.", "An attractive and artistically inclined partner is indicated. Married life tends to be pleasant and harmonious."),
        [Rasi.Vrishchika] = ("ஆழமான பிணைப்பு கொண்ட துணைவர் அமைவர். உறவில் மறைமுக தன்மை இருக்கலாம்.", "A deeply bonded, loyal partner is indicated. Some secrecy within the relationship is natural."),
        [Rasi.Dhanus]     = ("ஞானமான மற்றும் சுதந்திரமான துணைவர் கிட்டுவர். கூட்டாக வளர்வது திருமணத்தை வலுப்படுத்தும்.", "A wise and freedom-loving partner is indicated. Growing together through shared learning strengthens the bond."),
        [Rasi.Makara]     = ("பொறுப்பான மற்றும் நீண்டகால சிந்தனையுள்ள துணைவர் அமைவர்.", "A responsible, long-term-oriented partner is indicated. Marriage brings stability and material progress."),
        [Rasi.Kumbha]     = ("நண்பர் போன்ற உறவை கொண்ட துணைவர் கிட்டுவர். தனித்துவத்தை மதிக்கும் உறவு சிறப்பு.", "A partner who is also a best friend is indicated. Relationships that honour individuality thrive best."),
        [Rasi.Meena]      = ("ஆன்மீக ரீதியில் இணக்கமான துணைவர் அமைவர். திருமண வாழ்வில் ரொமாண்டிக் சுபாவம் இருக்கும்.", "A spiritually compatible, romantic partner is indicated. Dreamlike idealism enriches the relationship."),
    };

    // ── Career (10th house) ───────────────────────────────────────────────────

    internal static readonly Dictionary<Rasi, (string Ta, string En)> CareerPredictions = new()
    {
        [Rasi.Mesha]      = ("செயல் திறன் தேவைப்படும் துறைகளில் — படை, போலீஸ், விளையாட்டு, தொழில்முனைவு — சிறப்பு கிட்டும்.", "Careers demanding action and initiative thrive — military, law enforcement, sports, or entrepreneurship."),
        [Rasi.Rishabha]   = ("நிதி, கலை, நில சொத்து, உணவு, இசை தொடர்பான துறைகளில் பொருளாதார வெற்றி கிட்டும்.", "Financial services, arts, real estate, food, or music bring material success."),
        [Rasi.Mithuna]    = ("தகவல் தொடர்பு, எழுத்து, ஊடகம், கல்வி, வர்த்தகம் ஆகியவற்றில் சிறந்த வாய்ப்புகள் உண்டு.", "Communication, writing, media, education, or trade offer excellent opportunities."),
        [Rasi.Kataka]     = ("சுகாதாரம், சமூக சேவை, கல்வி, உணவு வணிகம், வரலாறு ஆகியவற்றில் வெற்றி பெறலாம்.", "Healthcare, social work, education, food business, or historical research bring fulfilment."),
        [Rasi.Simha]      = ("நிர்வாகம், அரசியல், கலை, நடிப்பு, தலைமைப் பதவிகளில் சிறப்பு கிட்டும்.", "Administration, politics, performing arts, or leadership roles bring prominence."),
        [Rasi.Kanya]      = ("சுகாதாரம், தரவு ஆய்வு, கணக்கு, எழுத்து, தொழில்நுட்பம் ஆகியவற்றில் சிறந்த வாய்ப்பு உண்டு.", "Healthcare, data analysis, accounting, writing, or technology offer excellent career prospects."),
        [Rasi.Tula]       = ("சட்டம், நீதி, தூதரகம், கலை, ஃபேஷன், உளவியல் ஆகியவற்றில் வெற்றி காணலாம்.", "Law, diplomacy, arts, fashion, or psychology are favourable career paths."),
        [Rasi.Vrishchika] = ("ஆய்வு, மருத்துவம், மனோதத்துவம், ரகசிய சேவைகள், பொறியியல் ஆகியவற்றில் வெற்றி உண்டு.", "Research, medicine, psychology, intelligence services, or engineering bring success."),
        [Rasi.Dhanus]     = ("கல்வி, சட்டம், மதம், வெளிநாட்டு தொடர்புகள், பயணம், தத்துவம் ஆகியவற்றில் சிறப்பு உண்டு.", "Education, law, religion, international affairs, travel, or philosophy bring recognition."),
        [Rasi.Makara]     = ("நிர்வாகம், அரசு சேவை, பொறியியல், கட்டுமானம், நிதி ஆகியவற்றில் மெல்ல உயர்வீர்கள்.", "Administration, government service, engineering, construction, or finance bring steady advancement."),
        [Rasi.Kumbha]     = ("தொழில்நுட்பம், அறிவியல், சமூக சேவை, ஆய்வு, பொறியியல் ஆகியவற்றில் சாதிப்பீர்கள்.", "Technology, science, social work, research, or engineering are highly favourable."),
        [Rasi.Meena]      = ("கலை, இசை, மருத்துவம், ஆன்மீகம், மனோதத்துவம், கடல் தொடர்பு தொழில்களில் வெற்றி உண்டு.", "Arts, music, medicine, spirituality, psychology, or maritime industries bring fulfilment."),
    };

    // ── Health ────────────────────────────────────────────────────────────────

    internal static readonly Dictionary<Rasi, (string Ta, string En)> HealthPredictions = new()
    {
        [Rasi.Mesha]      = ("தலை, முகம் தொடர்பான ஆரோக்கியத்தில் கவனம் தேவை. போதுமான ஓய்வு எடுக்கவும்.", "Head and face-related health needs attention. Adequate rest prevents burnout."),
        [Rasi.Rishabha]   = ("தொண்டை, கழுத்து மற்றும் தைராய்டு தொடர்பான விஷயங்களில் கவனமாக இருக்கவும்.", "Throat, neck, and thyroid health warrant attention. Regular checkups are recommended."),
        [Rasi.Mithuna]    = ("நுரையீரல், கை, தோள்பட்டை ஆரோக்கியத்தில் கவனம் தேவை. மன அழுத்தத்தை தவிர்க்கவும்.", "Lungs, arms, and shoulders need care. Avoiding mental stress is important."),
        [Rasi.Kataka]     = ("மார்பு, வயிறு, மனநிலை சார்ந்த ஆரோக்கியம் கவனிக்கவும். உணர்ச்சி சமன்பாடு நலம் தரும்.", "Chest, stomach, and emotional health need care. Emotional balance directly impacts physical wellbeing."),
        [Rasi.Simha]      = ("இதயம், மேல் முதுகு, கண் ஆரோக்கியத்தில் கவனம் தேவை. தொடர் உடற்பயிற்சி நலன் தரும்.", "Heart, upper back, and eye health need attention. Regular exercise is especially beneficial."),
        [Rasi.Kanya]      = ("செரிமானம், குடல், நரம்பு மண்டல ஆரோக்கியம் கவனிக்கவும். ஆரோக்கியமான உணவுப்பழக்கம் முக்கியம்.", "Digestion, intestines, and nervous system need care. A disciplined diet is very beneficial."),
        [Rasi.Tula]       = ("சிறுநீரகம், இடுப்பு பகுதி ஆரோக்கியத்தில் கவனம் தேவை. நீர் அதிகம் குடிக்கவும்.", "Kidneys and lower back need attention. Staying well hydrated is important."),
        [Rasi.Vrishchika] = ("இனப்பெருக்க உறுப்புகள், மலர்ச்சி சக்தி கவனிக்கவும். பாதுகாப்பான உணவுப்பழக்கம் அவசியம்.", "Reproductive system and elimination organs need care. Safe dietary habits are important."),
        [Rasi.Dhanus]     = ("தொடை, இடுப்பு, கல்லீரல் ஆரோக்கியத்தில் கவனம் தேவை. நிறைய நடைபயிற்சி நலம் தரும்.", "Hips, thighs, and liver health need attention. Walking and outdoor activity are highly beneficial."),
        [Rasi.Makara]     = ("முழங்கால், எலும்பு, தோல் தொடர்பான ஆரோக்கியம் கவனிக்கவும். குளிரில் கவனமாக இருக்கவும்.", "Knees, bones, and skin health need care. Protecting yourself from cold and damp conditions is important."),
        [Rasi.Kumbha]     = ("கணுக்கால், குருதி ஓட்டம், நரம்பு மண்டலம் கவனிக்கவும். தொடர் சுறுசுறுப்பான வாழ்க்கை முறை நலன் தரும்.", "Ankles, circulation, and nervous system need care. Staying active benefits your health greatly."),
        [Rasi.Meena]      = ("கால், நுரையீரல், மன அமைதி கவனிக்கவும். ஆன்மீக சிந்தனை மன ஆரோக்கியத்திற்கு நலன் தரும்.", "Feet, lymph system, and mental peace need care. Spiritual practices greatly benefit mental health."),
    };

    // ── Yoga Descriptions ─────────────────────────────────────────────────────

    internal static readonly Dictionary<string, (string Ta, string En)> YogaDescriptions = new()
    {
        ["GajakesariYoga"] = (
            "கஜகேசரி யோகம் — குரு கேந்திரத்தில் இருப்பதால் ஞானம், செல்வம் மற்றும் புகழ் உண்டாகும்.",
            "Gajakesari Yoga — Jupiter in a Kendra from Moon brings wisdom, wealth, and renown."),
        ["BudhadityaYoga"] = (
            "புதாதித்ய யோகம் — சூரியன் மற்றும் புதன் ஒன்றிணைவதால் அறிவாற்றல் மற்றும் கல்வியில் சிறப்பு.",
            "Budhaditya Yoga — Sun-Mercury conjunction brings exceptional intellect and scholarship."),
        ["HamsaYoga"] = (
            "ஹம்ச யோகம் — குரு கேந்திரத்தில் உயர்நிலையில் இருப்பதால் சுத்தமான குணம் மற்றும் ஆன்மீக செல்வம்.",
            "Hamsa Yoga — Jupiter strong in a Kendra brings a pure character, spiritual wealth, and great learning."),
        ["MalavyaYoga"] = (
            "மாலவ்ய யோகம் — சுக்கிரன் கேந்திரத்தில் உயர்நிலையில் — அழகு, ஐஸ்வரியம், கலை ஆகியவற்றில் சிறப்பு.",
            "Malavya Yoga — Venus strong in a Kendra bestows beauty, luxury, and artistic excellence."),
        ["RuchakaYoga"] = (
            "ருசக யோகம் — செவ்வாய் கேந்திரத்தில் உயர்நிலையில் — வீரம், தலைமை, மற்றும் வெற்றி.",
            "Ruchaka Yoga — Mars strong in a Kendra brings courage, leadership, and decisive victories."),
        ["BhadraYoga"] = (
            "பத்ர யோகம் — புதன் கேந்திரத்தில் உயர்நிலையில் — நுண்ணறிவு, வணிக திறமை மற்றும் சொல்வன்மை.",
            "Bhadra Yoga — Mercury strong in a Kendra bestows sharp intellect, business acumen, and eloquence."),
        ["SasaYoga"] = (
            "சஸ யோகம் — சனி கேந்திரத்தில் உயர்நிலையில் — நிர்வாக திறன், ஒழுக்கம் மற்றும் நீண்ட ஆயுள்.",
            "Sasa Yoga — Saturn strong in a Kendra brings administrative ability, discipline, and longevity."),
    };

    // ── Dosha Remedies ────────────────────────────────────────────────────────

    internal static readonly Dictionary<string, (string Ta, string En)> DoshaRemedies = new()
    {
        ["MangalDosha"] = (
            "செவ்வாய் தோஷம் (குஜ தோஷம்) — செவ்வாய்க்கிழமை விரதம், பசு நடை, குஜன் ஹோமம் செய்வது " +
            "தோஷத்தை குறைக்கும். நல்ல பொருத்தம் உள்ளவரிடம் திருமணம் செய்து கொள்வது நலம்.",
            "Mangal Dosha (Kuja Dosha) — Fasting on Tuesdays, donating red items, performing Kuja Homa, " +
            "and marrying a person with matching Dosha will mitigate its effects."),
        ["KalaSarpaDosha"] = (
            "கால சர்ப்ப தோஷம் — காலசர்ப்ப பூஜை, நாக பஞ்சமி விரதம், திருவனந்தபுரத்தில் வழிபடுவது " +
            "நலம் தரும். குரு திசையில் நல்ல பலன் கிட்டும்.",
            "Kala Sarpa Dosha — Performing Kala Sarpa Puja, fasting on Naga Panchami, " +
            "and worshipping at Thiruvananthapuram or Nagapattinam will bring relief."),
        ["GuruChandalYoga"] = (
            "குரு சண்டால யோகம் — குருவந்தனம், குரு நவக்கிரக பூஜை, வியாழக்கிழமை விரதம் மற்றும் " +
            "பசுமரம் வளர்ப்பது நல்ல பலன் தரும்.",
            "Guru Chandal Yoga — Worshipping Jupiter, performing Guru Navagraha Puja, " +
            "fasting on Thursdays, and tending to a Peepal tree will bring positive results."),
        ["PitruDosha"] = (
            "பித்ரு தோஷம் — அமாவாசை தர்ப்பணம், பித்ரு சாந்தி ஹோமம், திண்டுக்கல் பிண்ட தானம் " +
            "ஆகியவை தோஷத்தை குறைக்கும். முன்னோர்களுக்கு நன்மை செய்யுங்கள்.",
            "Pitru Dosha — Performing Amavasai Tarpan, Pitru Shanti Homa, Pind Daan at Gaya, " +
            "and acts of charity in memory of ancestors will greatly reduce this Dosha."),
    };

    // ── Wealth / Finance ──────────────────────────────────────────────────────

    internal static readonly Dictionary<Rasi, (string Ta, string En)> WealthPredictions = new()
    {
        [Rasi.Mesha]      = ("உழைப்பால் சம்பாதிப்பீர்கள். முதலீட்டில் கவனம் தேவை. சொத்து சேர்க்கை மெல்ல நடக்கும்.", "Wealth is earned through effort. Exercise care in investments. Property accumulation happens gradually."),
        [Rasi.Rishabha]   = ("பொருளாதார வாழ்க்கை நிலையாக இருக்கும். சொத்து, நிலம், ஆபரணம் வழியில் செல்வம் சேரும்.", "Financial life is stable. Wealth accumulates through property, land, and jewellery."),
        [Rasi.Mithuna]    = ("வர்த்தகம், தொடர்பு திறன் மூலம் வருவாய் உண்டு. பலதரப்பட்ட வருமான வழிகள் இருக்கும்.", "Income comes through trade and communication skills. Multiple income sources are likely."),
        [Rasi.Kataka]     = ("குடும்பத்தில் சேமிப்பு பழக்கம் இருக்கும். மரபுவழி செல்வம் அல்லது சொத்து கிட்டலாம்.", "A savings habit runs in the family. Inherited wealth or property is possible."),
        [Rasi.Simha]      = ("செல்வம் மதிப்பிற்காக செலவிடப்படும். உயர் வாழ்க்கை தரம் பராமரிக்கப்படும்.", "Wealth is spent for status and prestige. A high standard of living is maintained."),
        [Rasi.Kanya]      = ("கவனமான சேமிப்பு மற்றும் முதலீட்டால் செல்வம் வளரும். கடன் தவிர்க்கவும்.", "Careful saving and prudent investment grow wealth. Avoiding debt is strongly advised."),
        [Rasi.Tula]       = ("பங்காளிகள் மூலம் வருவாய் உண்டு. கலை, அழகு தொடர்பு துறைகளில் நல்ல சம்பாத்தியம்.", "Income through partnerships is indicated. Beauty, art, and luxury sectors bring good earnings."),
        [Rasi.Vrishchika] = ("பிறரின் செல்வம், மரபு, காப்பீடு மூலம் வருவாய் உண்டாகலாம். முதலீட்டில் திறமை இருக்கும்.", "Income through others' resources, inheritance, or insurance is possible. Investment acumen is a strength."),
        [Rasi.Dhanus]     = ("வெளிநாட்டு தொடர்பு, கல்வி, சட்டம் மூலம் வருவாய் உண்டு. வாழ்க்கை பொருளாதாரத்தில் நல்லது.", "Income through foreign connections, education, or law is indicated. Overall financial life is good."),
        [Rasi.Makara]     = ("மெல்ல மெல்ல செல்வம் சேரும். நடு வயதிற்கு பிறகு பொருளாதாரம் மேம்படும்.", "Wealth accumulates steadily. Financial situation improves markedly in middle and later life."),
        [Rasi.Kumbha]     = ("புதுமையான யோசனைகள் மூலம் வருமானம் உண்டாகும். சொத்து சேர்க்கை மெல்ல நடக்கும்.", "Innovative ideas generate income. Property and wealth accumulate gradually but surely."),
        [Rasi.Meena]      = ("கலை, ஆன்மீகம் தொடர்பான துறைகளில் வருமானம் உண்டு. சேமிப்பு பழக்கம் வளர்த்துக்கொள்ள வேண்டும்.", "Income through arts or spiritual fields is indicated. Cultivating a savings habit is important."),
    };
}
