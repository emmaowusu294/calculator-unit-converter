using System.Globalization;
using CalculatorUnitConverter.Core;

namespace CalculatorUnitConverter.App;

// Shows the menu, reads the user's input and prints results.
public class CalculatorConsole
{
    // Where text is read from and written to (the real console, or fakes in tests).
    private readonly TextReader _input;
    private readonly TextWriter _output;

    // The Core classes that do the actual maths.
    private readonly Calculator _calculator = new();
    private readonly UnitConverter _units = new();
    private readonly CurrencyConverter _currency = new();

    public CalculatorConsole(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    // Runs the app until the user quits or the input ends.
    public void Run()
    {
        try
        {
            RunMenuLoop();
        }
        catch (EndOfStreamException)
        {
            // Input ended (e.g. Ctrl+Z / Ctrl+D or piped input ran out), so say goodbye and stop.
            _output.WriteLine();
            _output.WriteLine("Input closed. Goodbye!");
        }
    }

    // Shows the menu again after each option until the user picks 0.
    private void RunMenuLoop()
    {
        while (true)
        {
            ShowMenu();
            string choice = ReadMenuChoice();

            if (choice == "0")
            {
                _output.WriteLine("Goodbye!");
                return;
            }

            RunOptionSafely(choice);
            _output.WriteLine();
        }
    }

    private void ShowMenu()
    {
        _output.WriteLine("=== Calculator & Unit Converter ===");
        _output.WriteLine("1. Add");
        _output.WriteLine("2. Subtract");
        _output.WriteLine("3. Multiply");
        _output.WriteLine("4. Divide");
        _output.WriteLine("5. Km -> Miles");
        _output.WriteLine("6. Miles -> Km");
        _output.WriteLine("7. Celsius -> Fahrenheit");
        _output.WriteLine("8. Fahrenheit -> Celsius");
        _output.WriteLine("9. GHS -> USD");
        _output.WriteLine("0. Exit");
    }

    // Trim lets " 1 " count as "1".
    private string ReadMenuChoice() => ReadLine("Choose an option: ").Trim();

    // Runs one option and shows errors from Core as messages instead of crashing.
    private void RunOptionSafely(string choice)
    {
        try
        {
            RunOption(choice);
        }
        catch (ArgumentException ex)
        {
            _output.WriteLine($"Error: {CleanMessage(ex)}");
        }
        catch (ArithmeticException ex)
        {
            // Covers DivideByZeroException and OverflowException.
            _output.WriteLine($"Error: {ex.Message}");
        }
    }

    // Matches the menu choice to the code that handles it.
    private void RunOption(string choice)
    {
        switch (choice)
        {
            case "1": RunArithmetic("+", _calculator.Add); break;
            case "2": RunArithmetic("-", _calculator.Subtract); break;
            case "3": RunArithmetic("*", _calculator.Multiply); break;
            case "4": RunArithmetic("/", _calculator.Divide); break;
            case "5": RunUnitConversion("km", "miles", _units.KmToMiles); break;
            case "6": RunUnitConversion("miles", "km", _units.MilesToKm); break;
            case "7": RunUnitConversion("C", "F", _units.CelsiusToFahrenheit); break;
            case "8": RunUnitConversion("F", "C", _units.FahrenheitToCelsius); break;
            case "9": RunCurrencyConversion(); break;
            default: _output.WriteLine("Invalid choice. Please enter a number from 0 to 9."); break;
        }
    }

    // Handles options 1 to 4.
    private void RunArithmetic(string symbol, Func<double, double, double> operation)
    {
        double a = ReadDouble("First number: ");
        double b = ReadDouble("Second number: ");
        double result = operation(a, b);
        _output.WriteLine($"Result: {Format(a)} {symbol} {Format(b)} = {Format(result)}");
    }

    // Handles options 5 to 8.
    private void RunUnitConversion(string fromUnit, string toUnit, Func<double, double> convert)
    {
        double value = ReadDouble($"Value in {fromUnit}: ");
        double result = convert(value);
        _output.WriteLine($"Result: {Format(value)} {fromUnit} = {Format(result)} {toUnit}");
    }

    // Handles option 9.
    private void RunCurrencyConversion()
    {
        decimal amount = ReadDecimal("Amount in GHS: ");
        decimal rate = ReadDecimal("Rate (GHS per 1 USD): ");
        decimal usd = _currency.GhsToUsd(amount, rate);
        _output.WriteLine($"Result: {amount.ToString(CultureInfo.InvariantCulture)} GHS = {usd.ToString("F2", CultureInfo.InvariantCulture)} USD");
    }

    // Asks again until the user types a valid finite number.
    private double ReadDouble(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value) && double.IsFinite(value))
            {
                return value;
            }

            _output.WriteLine("Invalid number. Use digits with '.' as the decimal separator (e.g. 3.5).");
        }
    }

    // Asks again until the user types a valid decimal (used for money).
    private decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            string text = ReadLine(prompt);
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
            {
                return value;
            }

            _output.WriteLine("Invalid amount. Use digits with '.' as the decimal separator (e.g. 100.50).");
        }
    }

    // Shows a prompt and reads one line; Run() catches the exception when there is no more input.
    private string ReadLine(string prompt)
    {
        _output.Write(prompt);
        return _input.ReadLine() ?? throw new EndOfStreamException();
    }

    // G10 trims float noise (0.1 + 0.2 shows 0.3) and uses E-notation for huge values.
    private static string Format(double value) => value.ToString("G10", CultureInfo.InvariantCulture);

    // Drops the " (Parameter 'x')" suffix .NET adds to argument exception messages.
    private static string CleanMessage(ArgumentException ex) =>
        ex.ParamName is null ? ex.Message : ex.Message.Replace($" (Parameter '{ex.ParamName}')", "");
}
