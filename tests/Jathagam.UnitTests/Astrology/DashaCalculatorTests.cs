using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Core;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

public class DashaCalculatorTests
{
    // Reference chart: Moon at ~43.5° sidereal (Rishabha, Rohini nakshatra)
    // Rohini = nakshatra 4 → dasha lord index = (4-1) % 9 = 3 → Moon
    // Moon dasha years = 10
    // posInNakshatra = 43.5 % (360/27) = 43.5 - 40.0 = 3.5°
    // remaining = (13.333 - 3.5) / 13.333 ≈ 0.7375
    // balance = 0.7375 * 10 ≈ 7.375 years

    private const double MoonLon = 43.5; // Rohini nakshatra
    private readonly DateOnly _birthDate = new(2000, 1, 1);

    [Fact]
    public void FirstDasha_ShouldBeMoon_ForRohiniMoon()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        dashas[0].Graha.Should().Be(Graha.Moon);
    }

    [Fact]
    public void FirstDashaBalance_ShouldBeApproximately7Point4Years()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        var firstDasha = dashas[0];

        double durationYears = (firstDasha.EndDate.ToDateTime(TimeOnly.MinValue)
            - firstDasha.StartDate.ToDateTime(TimeOnly.MinValue)).TotalDays / 365.25;

        durationYears.Should().BeApproximately(7.375, 0.05);
    }

    [Fact]
    public void Returns9MahaDashas()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        dashas.Should().HaveCount(9);
    }

    [Fact]
    public void EachMahaDasha_Has9Antaras()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        foreach (var dasha in dashas)
            dasha.Antaras.Should().HaveCount(9, $"Maha Dasha of {dasha.Graha} should have 9 antaras");
    }

    [Fact]
    public void DashaDates_AreContiguous()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        for (int i = 1; i < dashas.Count; i++)
        {
            dashas[i].StartDate.Should().Be(dashas[i - 1].EndDate,
                $"Maha Dasha {i} start should equal previous end");
        }
    }

    [Fact]
    public void AntaraDates_AreContiguous_WithinMahaDasha()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        foreach (var maha in dashas)
        {
            for (int j = 1; j < maha.Antaras.Count; j++)
            {
                maha.Antaras[j].StartDate.Should().Be(maha.Antaras[j - 1].EndDate,
                    $"Antara {j} start should equal previous end within {maha.Graha} dasha");
            }
        }
    }

    [Fact]
    public void TotalDashaSpan_ShouldBeLessThan120Years()
    {
        var dashas = DashaCalculator.Calculate(_birthDate, MoonLon);
        double totalYears = (dashas[^1].EndDate.ToDateTime(TimeOnly.MinValue)
            - dashas[0].StartDate.ToDateTime(TimeOnly.MinValue)).TotalDays / 365.25;

        // 9 dashas shown = balance of first + 8 full subsequent dashas < 120 years
        totalYears.Should().BeLessThan(120.0)
            .And.BeGreaterThan(100.0, "should cover most of the cycle");
    }

    [Theory]
    [InlineData(0.5,   Graha.Ketu)]     // Ashwini (nakshatra 1)  → (1-1)%9=0 → Ketu
    [InlineData(20.0,  Graha.Venus)]    // Bharani mid (~20°)      → (2-1)%9=1 → Venus
    [InlineData(27.5,  Graha.Sun)]      // Krittika (~27.5°)       → (3-1)%9=2 → Sun
    [InlineData(53.5,  Graha.Mars)]     // Mrigashira (~53.5°)     → (5-1)%9=4 → Mars
    public void StartsWithCorrectLord_ForGivenMoonPosition(double moonLon, Graha expectedLord)
    {
        var dashas = DashaCalculator.Calculate(_birthDate, moonLon);
        dashas[0].Graha.Should().Be(expectedLord, $"Moon at {moonLon}°");
    }
}
