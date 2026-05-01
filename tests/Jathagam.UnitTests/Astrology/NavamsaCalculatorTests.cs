using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Core;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

public class NavamsaCalculatorTests
{
    // Classic Navamsa lookup table spot-checks:
    // Mesha 0°-3°20' → Navamsa Mesha (Fire start = Mesha)
    // Mesha 3°20'-6°40' → Navamsa Rishabha
    // Rishabha 0°-3°20' → Navamsa Makara (Earth start = Makara)
    // Kataka 0°-3°20' → Navamsa Kataka (Water start = Kataka)

    [Theory]
    [InlineData(0.0,   Rasi.Mesha)]      // Mesha 1st pada → Navamsa Mesha
    [InlineData(3.5,   Rasi.Rishabha)]   // Mesha 2nd pada → Navamsa Rishabha
    [InlineData(6.8,   Rasi.Mithuna)]    // Mesha 3rd pada
    [InlineData(10.1,  Rasi.Kataka)]     // Mesha 4th pada
    [InlineData(30.0,  Rasi.Makara)]     // Rishabha 1st pada (Earth → starts Makara)
    [InlineData(60.0,  Rasi.Tula)]       // Mithuna 1st pada (Air → starts Tula)
    [InlineData(90.0,  Rasi.Kataka)]     // Kataka 1st pada (Water → starts Kataka)
    public void GetNavamsaRasi_MatchesClassicLookup(double lon, Rasi expected)
    {
        NavamsaCalculator.GetNavamsaRasi(lon).Should().Be(expected, $"at {lon}°");
    }

    [Fact]
    public void NavamsaAlwaysValidRasi()
    {
        for (int i = 0; i < 360; i++)
        {
            var rasi = NavamsaCalculator.GetNavamsaRasi(i);
            ((int)rasi).Should().BeInRange(1, 12);
        }
    }
}
