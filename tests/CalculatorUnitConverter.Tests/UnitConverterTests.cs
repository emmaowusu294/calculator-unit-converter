using CalculatorUnitConverter.Core;

namespace CalculatorUnitConverter.Tests;

public class UnitConverterTests
{
    // Doubles have tiny rounding errors, so results are compared to 8 decimal places.
    private const int Precision = 8;

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1.609344, 1)]
    [InlineData(10, 6.2137119224)]
    public void KmToMiles_ValidDistance_ReturnsMiles(double km, double expectedMiles)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: convert km to miles.
        double miles = converter.KmToMiles(km);

        // Assert: the distance in miles is correct.
        Assert.Equal(expectedMiles, miles, Precision);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1.609344)]
    [InlineData(26.2, 42.1648128)]
    public void MilesToKm_ValidDistance_ReturnsKm(double miles, double expectedKm)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: convert miles to km.
        double km = converter.MilesToKm(miles);

        // Assert: the distance in km is correct.
        Assert.Equal(expectedKm, km, Precision);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.001)]
    public void KmToMiles_NegativeDistance_ThrowsArgumentOutOfRangeException(double km)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: wrap the call so the exception can be checked.
        Action act = () => converter.KmToMiles(km);

        // Assert: a negative distance is rejected.
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(-0.001)]
    public void MilesToKm_NegativeDistance_ThrowsArgumentOutOfRangeException(double miles)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: wrap the call so the exception can be checked.
        Action act = () => converter.MilesToKm(miles);

        // Assert: a negative distance is rejected.
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    // The last case is absolute zero itself, which is allowed.
    [Theory]
    [InlineData(0, 32)]
    [InlineData(100, 212)]
    [InlineData(-40, -40)]
    [InlineData(36.6, 97.88)]
    [InlineData(-273.15, -459.67)]
    public void CelsiusToFahrenheit_KnownPoint_ReturnsFahrenheit(double celsius, double expectedFahrenheit)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: convert Celsius to Fahrenheit.
        double fahrenheit = converter.CelsiusToFahrenheit(celsius);

        // Assert: the temperature in Fahrenheit is correct.
        Assert.Equal(expectedFahrenheit, fahrenheit, Precision);
    }

    // The last case is absolute zero itself, which is allowed.
    [Theory]
    [InlineData(32, 0)]
    [InlineData(212, 100)]
    [InlineData(-40, -40)]
    [InlineData(97.88, 36.6)]
    [InlineData(-459.67, -273.15)]
    public void FahrenheitToCelsius_KnownPoint_ReturnsCelsius(double fahrenheit, double expectedCelsius)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: convert Fahrenheit to Celsius.
        double celsius = converter.FahrenheitToCelsius(fahrenheit);

        // Assert: the temperature in Celsius is correct.
        Assert.Equal(expectedCelsius, celsius, Precision);
    }

    [Theory]
    [InlineData(-273.16)]
    [InlineData(-1000)]
    public void CelsiusToFahrenheit_BelowAbsoluteZero_ThrowsArgumentOutOfRangeException(double celsius)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: wrap the call so the exception can be checked.
        Action act = () => converter.CelsiusToFahrenheit(celsius);

        // Assert: an impossible temperature is rejected.
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(-459.68)]
    [InlineData(-1000)]
    public void FahrenheitToCelsius_BelowAbsoluteZero_ThrowsArgumentOutOfRangeException(double fahrenheit)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: wrap the call so the exception can be checked.
        Action act = () => converter.FahrenheitToCelsius(fahrenheit);

        // Assert: an impossible temperature is rejected.
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3.7)]
    [InlineData(12345.678)]
    public void KmToMiles_ConvertedBackToKm_ReturnsOriginal(double originalKm)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: convert to miles and back again.
        double km = converter.MilesToKm(converter.KmToMiles(originalKm));

        // Assert: we get the starting distance back.
        Assert.Equal(originalKm, km, Precision);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-17.3)]
    [InlineData(1234.5)]
    public void CelsiusToFahrenheit_ConvertedBackToCelsius_ReturnsOriginal(double originalCelsius)
    {
        // Arrange: create the converter.
        var converter = new UnitConverter();

        // Act: convert to Fahrenheit and back again.
        double celsius = converter.FahrenheitToCelsius(converter.CelsiusToFahrenheit(originalCelsius));

        // Assert: we get the starting temperature back.
        Assert.Equal(originalCelsius, celsius, Precision);
    }
}
