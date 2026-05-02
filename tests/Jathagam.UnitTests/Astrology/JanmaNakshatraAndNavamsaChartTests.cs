using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology;
using Jathagam.Services.Astrology.Constants;
using Jathagam.Services.Astrology.Core;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

/// <summary>
/// Tests for:
///  - JanmaNakshatra population in ChartCalculationResultDto
///  - Navamsa chart cell generation (NavamsaSouthIndianCells)
///  - LagnaDto.NavamsaRasi
///  - PlanetPositionDto.NakshatraTamil and PadaTamilLabel
///  - Tamil name tables in VedicNames
/// </summary>
public class JanmaNakshatraAndNavamsaChartTests
{
    private static readonly BirthInputDto ReferenceInput = new(
        Name: "Test Person",
        Gender: Gender.Male,
        DateOfBirth: new DateOnly(2000, 1, 1),
        TimeOfBirth: new TimeOnly(12, 0, 0),
        IsUnknownTime: false,
        BirthplaceName: "Chennai, Tamil Nadu",
        Latitude: 13.0827m,
        Longitude: 80.2707m,
        TimezoneId: "Asia/Kolkata",
        CountryCode: "IN",
        State: "Tamil Nadu",
        City: "Chennai",
        ChartStyle: ChartStyle.South,
        Language: "ta",
        Ayanamsa: Ayanamsa.Lahiri
    );

    private readonly AstrologyEngine _engine = new();

    // ── JanmaNakshatra ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Calculate_JanmaNakshatra_IsNotNull()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.JanmaNakshatra.Should().NotBeNull();
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_NakshatraIsValidEnum()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        ((int)result.JanmaNakshatra.Nakshatra).Should().BeInRange(1, 27);
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_PadaIsOneToFour()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.JanmaNakshatra.Pada.Should().BeInRange(1, 4);
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_TamilNameIsNotEmpty()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.JanmaNakshatra.NakshatraTamil.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_PadaTamilLabelIsNotEmpty()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.JanmaNakshatra.PadaTamilLabel.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_LordIsValidGrahaName()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var validLords = Enum.GetNames<Graha>();
        validLords.Should().Contain(result.JanmaNakshatra.NakshatraLord,
            "the Nakshatra lord must be a valid Graha name");
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_MoonLongitudeMatchesMoonPlanet()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var moon = result.PlanetaryPositions.First(p => p.Graha == Graha.Moon);
        result.JanmaNakshatra.MoonLongitude.Should().Be(moon.Longitude,
            "JanmaNakshatra.MoonLongitude must equal Moon planet longitude");
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_MatchesMoonNakshatraAndPada()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var moon = result.PlanetaryPositions.First(p => p.Graha == Graha.Moon);

        result.JanmaNakshatra.Nakshatra.Should().Be(moon.Nakshatra,
            "JanmaNakshatra.Nakshatra must match Moon's nakshatra");
        result.JanmaNakshatra.Pada.Should().Be(moon.Pada,
            "JanmaNakshatra.Pada must match Moon's pada");
    }

    [Fact]
    public async Task Calculate_JanmaNakshatra_TamilNameMatchesMoonNakshatraTamil()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var moon = result.PlanetaryPositions.First(p => p.Graha == Graha.Moon);

        result.JanmaNakshatra.NakshatraTamil.Should().Be(moon.NakshatraTamil,
            "JanmaNakshatra Tamil name must match Moon's NakshatraTamil");
    }

    // ── Navamsa chart (D9) cells ────────────────────────────────────────────────

    [Fact]
    public async Task Calculate_NavamsaSouthIndianCells_Has12Cells()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.ChartData.NavamsaSouthIndianCells.Should().HaveCount(12,
            "South Indian navamsa chart must have exactly 12 active cells");
    }

    [Fact]
    public async Task Calculate_NavamsaSouthIndianCells_ExactlyOneLagna()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.ChartData.NavamsaSouthIndianCells.Count(c => c.IsLagna)
            .Should().Be(1, "exactly one navamsa cell should be flagged IsLagna");
    }

    [Fact]
    public async Task Calculate_NavamsaSouthIndianCells_LagnaRasiEqualsNavamsaLagnaRasi()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var lagnaCell = result.ChartData.NavamsaSouthIndianCells.Single(c => c.IsLagna);
        lagnaCell.Rasi.Should().Be(result.Lagna.NavamsaRasi,
            "the navamsa lagna cell's Rasi must equal LagnaDto.NavamsaRasi");
    }

    [Fact]
    public async Task Calculate_NavamsaSouthIndianCells_AllRasisAreValid()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        foreach (var cell in result.ChartData.NavamsaSouthIndianCells)
            ((int)cell.Rasi).Should().BeInRange(1, 12, $"cell position {cell.Position}");
    }

    [Fact]
    public async Task Calculate_NavamsaSouthIndianCells_AllPositionsAreActive()
    {
        // Active south Indian positions (excludes centre cells 5,6,9,10)
        int[] activePosistions = [0, 1, 2, 3, 4, 7, 8, 11, 12, 13, 14, 15];
        var result = await _engine.CalculateAsync(ReferenceInput);
        var positions = result.ChartData.NavamsaSouthIndianCells.Select(c => c.Position).ToArray();
        positions.Should().BeEquivalentTo(activePosistions,
            "navamsa chart must only contain active (non-centre) positions");
    }

    [Fact]
    public async Task Calculate_NavamsaSouthIndianCells_TotalGrahasEqualsNinePlanets()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        int total = result.ChartData.NavamsaSouthIndianCells.Sum(c => c.Grahas.Count);
        total.Should().Be(9, "all 9 planets must appear exactly once across navamsa cells");
    }

    // ── LagnaDto.NavamsaRasi ────────────────────────────────────────────────────

    [Fact]
    public async Task Calculate_Lagna_NavamsaRasiIsValidRasi()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        ((int)result.Lagna.NavamsaRasi).Should().BeInRange(1, 12);
    }

    // ── PlanetPositionDto Tamil fields ──────────────────────────────────────────

    [Fact]
    public async Task Calculate_AllPlanets_HaveNonEmptyNakshatraTamil()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        foreach (var p in result.PlanetaryPositions)
            p.NakshatraTamil.Should().NotBeNullOrWhiteSpace($"{p.Graha} must have Tamil nakshatra name");
    }

    [Fact]
    public async Task Calculate_AllPlanets_HaveNonEmptyPadaTamilLabel()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        foreach (var p in result.PlanetaryPositions)
            p.PadaTamilLabel.Should().NotBeNullOrWhiteSpace($"{p.Graha} must have Tamil pada label");
    }

    // ── VedicNames Tamil tables ─────────────────────────────────────────────────

    [Fact]
    public void VedicNames_NakshatraTamilNames_CoversAll27Nakshatras()
    {
        var names = VedicNames.NakshatraTamilNames;
        names.Should().HaveCount(27, "there are exactly 27 nakshatras");
        foreach (Nakshatra n in Enum.GetValues<Nakshatra>())
            names.Should().ContainKey(n, $"{n} must have a Tamil name");
    }

    [Fact]
    public void VedicNames_PadaTamilLabels_HasFourValidLabels()
    {
        // Index 0 is unused; indices 1-4 must be non-empty
        VedicNames.PadaTamilLabels.Should().HaveCount(5, "array must have indices 0-4");
        for (int i = 1; i <= 4; i++)
            VedicNames.PadaTamilLabels[i].Should().NotBeNullOrWhiteSpace($"pada {i} must have a label");
    }

    [Fact]
    public void VedicNames_PadaTamilLabels_AllDistinct()
    {
        var usedLabels = VedicNames.PadaTamilLabels.Skip(1).ToArray();
        usedLabels.Should().OnlyHaveUniqueItems("each pada label must be distinct");
    }

    // ── Navamsa chart boundary correctness ─────────────────────────────────────

    /// <summary>
    /// For a person born with exactly 0° sidereal lagna (Mesha start),
    /// the navamsa lagna should be Mesha (first navamsa of a fire sign starts Mesha).
    /// Verified via NavamsaCalculator directly.
    /// </summary>
    // Navamsa boundary verification using the element-based starting-sign formula:
    //   Fire  (Mesha/Simha/Dhanus)    → starts Mesha    (1)
    //   Earth (Rishabha/Kanya/Makara) → starts Makara  (10)
    //   Air   (Mithuna/Tula/Kumbha)   → starts Tula     (7)
    //   Water (Kataka/Vrishchika/Meena)→ starts Kataka  (4)
    //
    // At 59.9° (Rishabha last navamsa): offset=8, Makara(9→0-based) → (9+8)%12=5 → Kanya
    // At 89.9° (Mithuna last navamsa):  offset=8, Tula  (6→0-based) → (6+8)%12=2 → Mithuna
    [Theory]
    [InlineData(0.0,   Rasi.Mesha)]      // Mesha 1st navamsa (Fire → Mesha)
    [InlineData(3.5,   Rasi.Rishabha)]   // Mesha 2nd navamsa → Rishabha
    [InlineData(29.9,  Rasi.Dhanus)]     // Mesha 9th navamsa → Dhanus
    [InlineData(30.0,  Rasi.Makara)]     // Rishabha 1st navamsa (Earth → Makara)
    [InlineData(59.9,  Rasi.Kanya)]      // Rishabha 9th navamsa → Kanya
    [InlineData(60.0,  Rasi.Tula)]       // Mithuna 1st navamsa (Air → Tula)
    [InlineData(89.9,  Rasi.Mithuna)]    // Mithuna 9th navamsa → Mithuna
    [InlineData(90.0,  Rasi.Kataka)]     // Kataka 1st navamsa (Water → Kataka)
    [InlineData(359.9, Rasi.Meena)]      // Meena 9th navamsa → Meena
    public void NavamsaCalculator_LagnaNavamsa_MatchesExpected(double longitude, Rasi expected)
    {
        NavamsaCalculator.GetNavamsaRasi(longitude).Should().Be(expected,
            $"sidereal longitude {longitude}° → navamsa {expected}");
    }
}
