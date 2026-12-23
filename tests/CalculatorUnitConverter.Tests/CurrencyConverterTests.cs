using CalculatorUnitConverter.Core;

namespace CalculatorUnitConverter.Tests;

// [InlineData] cannot hold decimals, so the tests take doubles and cast them to decimal.
public class CurrencyConverterTests
{
    [Theory]
    [InlineData(155, 15.5, 10)]
    [InlineData(100, 12.5, 8)]
    [InlineData(5, 0.5, 10)]
    public void GhsToUsd_ValidAmountAndRate_ReturnsUsd(double amount, double rate, double expectedUsd)
    {
        // Arrange: create the converter.
        var converter = new CurrencyConverter();

        // Act: convert GHS to USD.
        decimal usd = converter.GhsToUsd((decimal)amount, (decimal)rate);

        // Assert: the amount in USD is correct.
        Assert.Equal((decimal)expectedUsd, usd);
    }

    // 0.125 and 0.145 are midpoints: they round up here, but banker's rounding would give 0.12 and 0.14.
    [Theory]
    [InlineData(10, 3, 3.33)]
    [InlineData(20, 3, 6.67)]
    [InlineData(0.125, 1, 0.13)]
    [InlineData(0.145, 1, 0.15)]
    public void GhsToUsd_MoreThanTwoDecimals_RoundsToCents(double amount, double rate, double expectedUsd)
    {
        // Arrange: create the converter.
        var converter = new CurrencyConverter();

        // Act: convert an amount that does not divide into whole cents.
        decimal usd = converter.GhsToUsd((decimal)amount, (decimal)rate);

        // Assert: the result is rounded to 2 decimal places, with midpoints away from zero.
        Assert.Equal((decimal)expectedUsd, usd);
    }

    [Fact]
    public void GhsToUsd_ZeroAmount_ReturnsZero()
    {
        // Arrange: create the converter.
        var converter = new CurrencyConverter();

        // Act: convert nothing.
        decimal usd = converter.GhsToUsd(0m, 15.5m);

        // Assert: zero GHS is zero USD.
        Assert.Equal(0m, usd);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-15.5)]
    public void GhsToUsd_ZeroOrNegativeRate_ThrowsArgumentOutOfRangeException(double rate)
    {
        // Arrange: create the converter.
        var converter = new CurrencyConverter();

        // Act: wrap the call so the exception can be checked.
        Action act = () => converter.GhsToUsd(100m, (decimal)rate);

        // Assert: the exception blames the rate.
        Assert.Throws<ArgumentOutOfRangeException>("ghsPerUsd", act);
    }

    [Fact]
    public void GhsToUsd_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        // Arrange: create the converter.
        var converter = new CurrencyConverter();

        // Act: wrap the call so the exception can be checked.
        Action act = () => converter.GhsToUsd(-0.01m, 15.5m);

        // Assert: the exception blames the amount.
        Assert.Throws<ArgumentOutOfRangeException>("amountGhs", act);
    }
}
