using CalculatorUnitConverter.App;

namespace CalculatorUnitConverter.Tests;

// Each input string is what the user types, with \n standing for the Enter key.
public class CalculatorConsoleTests
{
    // Only the first line of the menu contains this text, so it shows how often the menu was printed.
    private const string MenuTitle = "=== Calculator & Unit Converter ===";

    [Theory]
    [InlineData("1\n2\n3\n0\n", "Result: 2 + 3 = 5")]
    [InlineData("2\n8\n3\n0\n", "Result: 8 - 3 = 5")]
    [InlineData("3\n2.5\n-4\n0\n", "Result: 2.5 * -4 = -10")]
    [InlineData("4\n10\n4\n0\n", "Result: 10 / 4 = 2.5")]
    [InlineData("5\n10\n0\n", "Result: 10 km = 6.213711922 miles")]
    [InlineData("6\n1\n0\n", "Result: 1 miles = 1.609344 km")]
    [InlineData("7\n100\n0\n", "Result: 100 C = 212 F")]
    [InlineData("8\n32\n0\n", "Result: 32 F = 0 C")]
    [InlineData("9\n155\n15.5\n0\n", "Result: 155 GHS = 10.00 USD")]
    public void Run_ValidOption_PrintsResult(string typedText, string expectedResult)
    {
        // Arrange: create a console with fake input and output.
        var output = new StringWriter();
        var console = new CalculatorConsole(new StringReader(typedText), output);

        // Act: run the app.
        console.Run();

        // Assert: the result line is printed.
        Assert.Contains(expectedResult, output.ToString());
    }

    [Theory]
    [InlineData("1\nabc\n2\n3\n0\n", "First number: ", "Invalid number.", "Result: 2 + 3 = 5")]
    [InlineData("1\n1,5\n2\n3\n0\n", "First number: ", "Invalid number.", "Result: 2 + 3 = 5")]
    [InlineData("9\nabc\n155\n15.5\n0\n", "Amount in GHS: ", "Invalid amount.", "Result: 155 GHS = 10.00 USD")]
    public void Run_NonNumberThenValidNumber_AsksAgain(string typedText, string prompt, string expectedMessage, string expectedResult)
    {
        // Arrange: create a console with fake input and output.
        var output = new StringWriter();
        var console = new CalculatorConsole(new StringReader(typedText), output);

        // Act: run the app.
        console.Run();

        // Assert: the message is shown, the same prompt appears twice, and the valid number is used.
        Assert.Contains(expectedMessage, output.ToString());
        Assert.Equal(2, CountOccurrences(output.ToString(), prompt));
        Assert.Contains(expectedResult, output.ToString());
    }

    [Theory]
    [InlineData("10")]
    [InlineData("-1")]
    [InlineData("hello")]
    [InlineData("")]
    public void Run_InvalidMenuChoice_ShowsMessageAndMenuAgain(string choice)
    {
        // Arrange: type a bad choice, then quit.
        var output = new StringWriter();
        var console = new CalculatorConsole(new StringReader($"{choice}\n0\n"), output);

        // Act: run the app.
        console.Run();

        // Assert: the message is shown and the menu is printed a second time.
        Assert.Contains("Invalid choice. Please enter a number from 0 to 9.", output.ToString());
        Assert.Equal(2, CountOccurrences(output.ToString(), MenuTitle));
    }

    [Theory]
    [InlineData("4\n10\n0\n0\n", "Error: Cannot divide by zero.")]
    [InlineData("1\n1.7e308\n1.7e308\n0\n", "Error: Result is too large to represent.")]
    [InlineData("2\n-1.7e308\n1.7e308\n0\n", "Error: Result is too large to represent.")]
    [InlineData("4\n1.7e308\n0.1\n0\n", "Error: Result is too large to represent.")]
    [InlineData("5\n-1\n0\n", "Error: Distance cannot be negative.")]
    [InlineData("7\n-300\n0\n", "Error: Temperature cannot be below absolute zero (-273.15 C).")]
    [InlineData("9\n100\n0\n0\n", "Error: Exchange rate must be greater than zero.")]
    public void Run_CalculationFails_ShowsMessageAndMenuAgain(string typedText, string expectedMessage)
    {
        // Arrange: create a console with fake input and output.
        var output = new StringWriter();
        var console = new CalculatorConsole(new StringReader(typedText), output);

        // Act: run the app.
        console.Run();

        // Assert: the whole message line matches and the app carries on to a second menu.
        Assert.Contains(expectedMessage + Environment.NewLine, output.ToString());
        Assert.Equal(2, CountOccurrences(output.ToString(), MenuTitle));
    }

    // The input ends at the menu, before a number, and in the middle of a currency conversion.
    [Theory]
    [InlineData("")]
    [InlineData("1\n2\n")]
    [InlineData("9\n155\n")]
    public void Run_InputEndsSuddenly_ExitsCleanly(string typedText)
    {
        // Arrange: create a console whose input runs out before the user quits.
        var output = new StringWriter();
        var console = new CalculatorConsole(new StringReader(typedText), output);

        // Act: run the app.
        console.Run();

        // Assert: Run() returned without crashing and the last line says goodbye.
        Assert.EndsWith("Input closed. Goodbye!" + Environment.NewLine, output.ToString());
    }

    [Fact]
    public void Run_QuitChosen_StopsReadingInput()
    {
        // Arrange: put an extra line after the 0 that should never be read.
        var input = new StringReader("0\nextra\n");
        var output = new StringWriter();
        var console = new CalculatorConsole(input, output);

        // Act: run the app.
        console.Run();

        // Assert: the app said goodbye and left the extra line unread.
        Assert.EndsWith("Choose an option: Goodbye!" + Environment.NewLine, output.ToString());
        Assert.Equal("extra", input.ReadLine());
    }

    // Counts how many times a piece of text appears in the output.
    private static int CountOccurrences(string text, string part) => text.Split(part).Length - 1;
}
