using CalculatorUnitConverter.Core;

namespace CalculatorUnitConverter.Tests;

public class CalculatorTests
{
    // Doubles have tiny rounding errors, so results are compared to 10 decimal places.
    private const int Precision = 10;

    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-2, -3, -5)]
    [InlineData(0.1, 0.2, 0.3)]
    [InlineData(7, 0, 7)]
    public void Add_TwoNumbers_ReturnsSum(double a, double b, double expected)
    {
        // Arrange: create the calculator.
        var calculator = new Calculator();

        // Act: add the numbers.
        double result = calculator.Add(a, b);

        // Assert: the sum is correct.
        Assert.Equal(expected, result, Precision);
    }

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(4, 10, -6)]
    [InlineData(-2, -3, 1)]
    [InlineData(5.5, 2.2, 3.3)]
    [InlineData(7, 0, 7)]
    public void Subtract_TwoNumbers_ReturnsDifference(double a, double b, double expected)
    {
        // Arrange: create the calculator.
        var calculator = new Calculator();

        // Act: subtract the second number from the first.
        double result = calculator.Subtract(a, b);

        // Assert: the difference is correct.
        Assert.Equal(expected, result, Precision);
    }

    [Theory]
    [InlineData(4, 5, 20)]
    [InlineData(-4, 5, -20)]
    [InlineData(-4, -5, 20)]
    [InlineData(1.5, 2.5, 3.75)]
    [InlineData(7, 0, 0)]
    public void Multiply_TwoNumbers_ReturnsProduct(double a, double b, double expected)
    {
        // Arrange: create the calculator.
        var calculator = new Calculator();

        // Act: multiply the numbers.
        double result = calculator.Multiply(a, b);

        // Assert: the product is correct.
        Assert.Equal(expected, result, Precision);
    }

    [Theory]
    [InlineData(20, 5, 4)]
    [InlineData(-20, 5, -4)]
    [InlineData(-20, -5, 4)]
    [InlineData(7.5, 2.5, 3)]
    [InlineData(1, 4, 0.25)]
    [InlineData(0, 5, 0)]
    public void Divide_TwoNumbers_ReturnsQuotient(double a, double b, double expected)
    {
        // Arrange: create the calculator.
        var calculator = new Calculator();

        // Act: divide the first number by the second.
        double result = calculator.Divide(a, b);

        // Assert: the quotient is correct.
        Assert.Equal(expected, result, Precision);
    }

    [Theory]
    [InlineData(10)]
    [InlineData(-10)]
    [InlineData(0)]
    public void Divide_ByZero_ThrowsDivideByZeroException(double a)
    {
        // Arrange: create the calculator.
        var calculator = new Calculator();

        // Act: wrap the call so the exception can be checked.
        Action act = () => calculator.Divide(a, 0);

        // Assert: dividing by zero is rejected.
        Assert.Throws<DivideByZeroException>(act);
    }

    [Theory]
    [InlineData(double.MaxValue, 2)]
    [InlineData(double.MaxValue, -2)]
    public void Multiply_ResultTooLarge_ThrowsOverflowException(double a, double b)
    {
        // Arrange: create the calculator.
        var calculator = new Calculator();

        // Act: wrap the call so the exception can be checked.
        Action act = () => calculator.Multiply(a, b);

        // Assert: the result does not fit in a double, so it is rejected.
        Assert.Throws<OverflowException>(act);
    }
}
