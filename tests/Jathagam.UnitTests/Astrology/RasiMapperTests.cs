using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Core;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

public class RasiMapperTests
{
    [Theory]
    [InlineData(0.0,   Rasi.Mesha)]      // 0° = start of Mesha
    [InlineData(15.0,  Rasi.Mesha)]      // 15° = mid Mesha
    [InlineData(29.99, Rasi.Mesha)]      // just before Rishabha
    [InlineData(30.0,  Rasi.Rishabha)]   // 30° = start of Rishabha
    [InlineData(60.0,  Rasi.Mithuna)]
    [InlineData(90.0,  Rasi.Kataka)]
    [InlineData(120.0, Rasi.Simha)]
    [InlineData(150.0, Rasi.Kanya)]
    [InlineData(180.0, Rasi.Tula)]
    [InlineData(210.0, Rasi.Vrishchika)]
    [InlineData(240.0, Rasi.Dhanus)]
    [InlineData(270.0, Rasi.Makara)]
    [InlineData(300.0, Rasi.Kumbha)]
    [InlineData(330.0, Rasi.Meena)]
    [InlineData(359.9, Rasi.Meena)]      // just before wrap
    public void GetRasi_ReturnsCorrectSign(double longitude, Rasi expected)
    {
        RasiMapper.GetRasi(longitude).Should().Be(expected);
    }

    [Theory]
    [InlineData(0.0,   0.0)]
    [InlineData(30.0,  0.0)]
    [InlineData(45.5,  15.5)]
    [InlineData(359.9, 29.9, 0.01)]
    public void GetDegreeInRasi_IsCorrect(double longitude, double expectedDeg, double tolerance = 0.001)
    {
        RasiMapper.GetDegreeInRasi(longitude).Should().BeApproximately(expectedDeg, tolerance);
    }

    [Fact]
    public void GetRasi_AllSignsBoundaries_AreSequential()
    {
        for (int i = 0; i < 12; i++)
        {
            double lon = i * 30.0;
            var rasi = RasiMapper.GetRasi(lon);
            ((int)rasi).Should().Be(i + 1, $"Rasi at {lon}° should be {i + 1}");
        }
    }
}
