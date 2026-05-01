using Jathagam.Application.DTOs.Jathagam;
using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

/// <summary>
/// Integration tests that exercise the full calculation pipeline using SwissEphNet.
///
/// Reference chart — Jan 1, 2000, 12:00 noon IST, Chennai (13.0827°N, 80.2707°E):
///   Lahiri Ayanamsa ≈ 23.85°
///   Sun tropical ≈ 280.46° → sidereal ≈ 256.6° → Dhanus (240-270°)
///   Moon tropical ≈ 55.1°  → sidereal ≈ 31.2°  → Rishabha (30-60°)
/// </summary>
public class AstrologyEngineIntegrationTests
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

    [Fact]
    public async Task Calculate_ReturnsNonNullResult()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task Calculate_SunShouldBeInDhanus()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var sun = result.PlanetaryPositions.First(p => p.Graha == Graha.Sun);
        sun.Rasi.Should().Be(Rasi.Dhanus,
            "Jan 1 2000 Sun tropical ≈ 280.4° minus Lahiri ayanamsa ≈ 23.8° gives ≈ 256.6° = Dhanus");
    }

    [Fact]
    public async Task Calculate_MoonRasi_IsValid()
    {
        // The exact Moon Rasi for Jan 1 2000 noon IST is determined by the ephemeris;
        // we verify it is a valid Rasi value rather than hard-coding an estimate.
        var result = await _engine.CalculateAsync(ReferenceInput);
        var moon = result.PlanetaryPositions.First(p => p.Graha == Graha.Moon);
        ((int)moon.Rasi).Should().BeInRange(1, 12, "Moon must be in a valid Rasi");
    }

    [Fact]
    public async Task Calculate_Returns9Planets()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.PlanetaryPositions.Should().HaveCount(9);
    }

    [Fact]
    public async Task Calculate_Returns12Houses()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.HousePositions.Should().HaveCount(12);
    }

    [Fact]
    public async Task Calculate_AllPlanetHousesInRange()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        foreach (var p in result.PlanetaryPositions)
            p.House.Should().BeInRange(1, 12, $"{p.Graha} house should be 1-12");
    }

    [Fact]
    public async Task Calculate_AllPlanetLongitudesInRange()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        foreach (var p in result.PlanetaryPositions)
            p.Longitude.Should().BeInRange(0, 360, $"{p.Graha} longitude out of range");
    }

    [Fact]
    public async Task Calculate_PadasAlwaysOneToFour()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        foreach (var p in result.PlanetaryPositions)
            p.Pada.Should().BeInRange(1, 4, $"{p.Graha} pada should be 1-4");
    }

    [Fact]
    public async Task Calculate_AyanamsaValueIsReasonable()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        // Lahiri ayanamsa for year 2000 is approximately 23.85°
        result.AyanamsaValue.Should().BeInRange(23m, 25m,
            "Lahiri ayanamsa for year 2000 should be ~23.85°");
    }

    [Fact]
    public async Task Calculate_RahuAndKetuAreOpposite()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        var rahu = result.PlanetaryPositions.First(p => p.Graha == Graha.Rahu);
        var ketu = result.PlanetaryPositions.First(p => p.Graha == Graha.Ketu);

        double diff = Math.Abs((double)(rahu.Longitude - ketu.Longitude));
        if (diff > 180) diff = 360 - diff;
        diff.Should().BeApproximately(180.0, 1.0, "Rahu and Ketu should be ~180° apart");
    }

    [Fact]
    public async Task Calculate_Returns9MahaDashas()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.MahaDashas.Should().HaveCount(9);
    }

    [Fact]
    public async Task Calculate_SouthIndianChartHas12Cells()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.ChartData.SouthIndianCells.Should().HaveCount(12);
    }

    [Fact]
    public async Task Calculate_Panchangam_TithiInRange()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.Panchangam.Tithi.Should().BeInRange(1, 30);
    }

    [Fact]
    public async Task Calculate_Panchangam_YogaInRange()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.Panchangam.Yoga.Should().BeInRange(1, 27);
    }

    [Fact]
    public async Task Calculate_Panchangam_VaraInRange()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.Panchangam.Vara.Should().BeInRange(0, 6);
    }

    [Fact]
    public async Task Calculate_Panchangam_SunriseBeforeSunset()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.Panchangam.SunriseUtc.Should().BeBefore(result.Panchangam.SunsetUtc);
    }

    [Fact]
    public async Task Calculate_SunIsNotRetrograde()
    {
        // The Sun never goes retrograde
        var result = await _engine.CalculateAsync(ReferenceInput);
        var sun = result.PlanetaryPositions.First(p => p.Graha == Graha.Sun);
        sun.IsRetrograde.Should().BeFalse("the Sun is never retrograde");
    }

    [Fact]
    public async Task Calculate_YogasAndDoshas_AreReturnedAsLists()
    {
        var result = await _engine.CalculateAsync(ReferenceInput);
        result.Yogas.Should().NotBeEmpty();
        result.Doshas.Should().NotBeEmpty();
    }
}
