using ParkingSystem.Core.Calculators;
using Xunit;

namespace ParkingSystem.Tests.Calculators;

public class ParkingCalculatorTests
{
    private readonly ParkingCalculator _calculator = new();

    [Theory]
    [InlineData(0, 1)]
    [InlineData(15, 1)]
    [InlineData(29, 1)]
    [InlineData(30, 1)]
    [InlineData(31, 2)]
    [InlineData(59, 2)]
    [InlineData(60, 2)]
    [InlineData(61, 2)]
    [InlineData(69, 2)]
    [InlineData(70, 2)]
    [InlineData(71, 3)]
    [InlineData(120, 3)]
    [InlineData(129, 3)]
    [InlineData(130, 3)]
    [InlineData(131, 4)]
    [InlineData(135, 4)]
    [InlineData(195, 5)]
    [InlineData(1440, 25)]
    public void ShouldCalculateCorrectPrice(
        int totalMinutes,
        int expectedPrice)
    {
        decimal result = _calculator.CalculatePrice(
            totalMinutes, 2.00m, 1.00m
        );

        Assert.Equal((decimal)expectedPrice, result);
    }

    [Fact]
    public void ShouldRejectNegativeMinutes()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _calculator.CalculatePrice(-30, 2.00m, 1.00m);
        });

        Assert.Equal("totalMinutes", exception.ParamName);
    }

    [Fact]
    public void ShouldRejectNegativeInitialHourPrice()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _calculator.CalculatePrice(30, -2.00m, 1.00m);
        });

        Assert.Equal("initialHourPrice", exception.ParamName);
    }

    [Fact]
    public void ShouldRejectNegativeAdditionalHourPrice()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            _calculator.CalculatePrice(30, 2.00m, -1.00m);
        });

        Assert.Equal("additionalHourPrice", exception.ParamName);
    }

    [Fact]
    public void ShouldCalculateUsingCustomPrices()
    {
        decimal result = _calculator.CalculatePrice(
            135, 5.50m, 2.25m
        );

        Assert.Equal(10.00m, result);
    }

    [Fact]
    public void ShouldRoundHalfPriceToTwoDecimalPlaces()
    {
        decimal result = _calculator.CalculatePrice(
            30, 3.01m, 1.00m
        );

        Assert.Equal(1.51m, result);
    }
}