using Jathagam.Domain.Enums;
using Jathagam.Services.Astrology.Core;
using FluentAssertions;

namespace Jathagam.UnitTests.Astrology;

public class HouseCalculatorTests
{
    [Theory]
    [InlineData(Rasi.Mesha, Rasi.Mesha, 1)]       // Planet in Lagna sign = house 1
    [InlineData(Rasi.Rishabha, Rasi.Mesha, 2)]    // Next sign = house 2
    [InlineData(Rasi.Meena, Rasi.Mesha, 12)]      // Last sign = house 12
    [InlineData(Rasi.Mesha, Rasi.Rishabha, 12)]   // Planet one behind Lagna = house 12
    [InlineData(Rasi.Kataka, Rasi.Mesha, 4)]
    [InlineData(Rasi.Makara, Rasi.Mesha, 10)]
    public void GetHouseNumber_IsCorrect(Rasi planetRasi, Rasi lagnaRasi, int expectedHouse)
    {
        HouseCalculator.GetHouseNumber(planetRasi, lagnaRasi).Should().Be(expectedHouse);
    }

    [Fact]
    public void BuildHousePositions_Returns12Positions()
    {
        var positions = HouseCalculator.BuildHousePositions(Rasi.Mesha);
        positions.Should().HaveCount(12);
    }

    [Fact]
    public void BuildHousePositions_House1_IsLagnaRasi()
    {
        var positions = HouseCalculator.BuildHousePositions(Rasi.Simha);
        positions[0].HouseNumber.Should().Be(1);
        positions[0].Rasi.Should().Be(Rasi.Simha);
    }

    [Fact]
    public void BuildHousePositions_AllHousesSequential()
    {
        var positions = HouseCalculator.BuildHousePositions(Rasi.Kataka);
        for (int i = 0; i < 12; i++)
            positions[i].HouseNumber.Should().Be(i + 1);
    }

    [Fact]
    public void BuildHousePositions_AllRasisAreDifferent()
    {
        var positions = HouseCalculator.BuildHousePositions(Rasi.Dhanus);
        var rasis = positions.Select(p => p.Rasi).ToList();
        rasis.Should().OnlyHaveUniqueItems("each house should have a unique Rasi");
    }
}
