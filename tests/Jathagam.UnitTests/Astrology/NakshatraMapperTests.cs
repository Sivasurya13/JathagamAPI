using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Core;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

public class NakshatraMapperTests
{
    private const double Span = 360.0 / 27.0; // 13.3333…

    // Avoid exact boundaries (multiples of Span) due to floating-point precision;
    // use mid-nakshatra longitudes or offsets instead.
    [Theory]
    [InlineData(0.001,              Nakshatra.Ashwini,         1)]  // just after start
    [InlineData(Span - 0.001,       Nakshatra.Ashwini,         4)]  // just before end
    [InlineData(Span + 0.001,       Nakshatra.Bharani,         1)]  // just past boundary
    [InlineData(Span * 2 + 0.001,   Nakshatra.Krittika,        1)]
    [InlineData(Span * 3 + 0.001,   Nakshatra.Rohini,          1)]  // mid-nakshatra
    [InlineData(Span * 25 + 0.5,    Nakshatra.UttaraBhadrapada,1)]  // clearly inside U.Bhadrapada
    [InlineData(Span * 26 + 0.5,    Nakshatra.Revati,          1)]  // clearly inside Revati
    public void GetNakshatraPada_ReturnsExpected(double lon, Nakshatra expectedNak, int expectedPada)
    {
        var (nak, pada) = NakshatraMapper.GetNakshatraPada(lon);
        nak.Should().Be(expectedNak, $"at longitude {lon}");
        pada.Should().Be(expectedPada, $"at longitude {lon}");
    }

    [Fact]
    public void AllNakshatrasAreCovered()
    {
        var seen = new HashSet<Nakshatra>();
        for (int n = 0; n < 27; n++)
        {
            double lon = n * Span + 0.5; // mid of each nakshatra
            var nak = NakshatraMapper.GetNakshatra(lon);
            seen.Add(nak);
        }
        seen.Should().HaveCount(27, "all 27 nakshatras should be reachable");
    }

    [Fact]
    public void PadaAlwaysInRange()
    {
        for (int i = 0; i <= 360; i++)
        {
            int pada = NakshatraMapper.GetPada(i);
            pada.Should().BeInRange(1, 4, $"at {i}°");
        }
    }
}
