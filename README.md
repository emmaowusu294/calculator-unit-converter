# Calculator & Unit Converter

[![CI](https://github.com/emmaowusu294/calculator-unit-converter/actions/workflows/ci.yml/badge.svg)](https://github.com/emmaowusu294/calculator-unit-converter/actions/workflows/ci.yml)

A C# .NET 10 console app that does basic arithmetic and a few common conversions:

- Add, subtract, multiply, divide
- Kilometres <-> miles
- Celsius <-> Fahrenheit
- Ghana cedis (GHS) -> US dollars (USD), using an exchange rate you type in

Bad input never crashes the app. Invalid numbers are re-prompted, invalid menu choices are reported, and errors such as dividing by zero or a rate of 0 or less are shown as messages.

## Requirements

- .NET 10 SDK (`dotnet --version` should print 10.x)

## How to run

From the repository root:

```bash
dotnet run --project src/CalculatorUnitConverter.App
```

Pick an option from the menu, then type the numbers when prompted. Use `.` as the decimal separator (e.g. `3.5`). Enter `0` to exit.

Example session:

```
=== Calculator & Unit Converter ===
1. Add
...
9. GHS -> USD
0. Exit
Choose an option: 9
Amount in GHS: 155
Rate (GHS per 1 USD): 15.5
Result: 155 GHS = 10.00 USD
```

## Testing

### How to run the tests

From the repository root:

```bash
dotnet test
```

There are 27 xUnit test methods. Many use `[Theory]` to check several inputs, so `dotnet test` reports 93 test cases. GitHub Actions also builds the project and runs the tests on every push and pull request to `main`.

### What is tested

- **`Calculator`** (6 methods): add, subtract, multiply and divide with normal values, negatives, decimals and zero; divide by zero; overflow.
- **`UnitConverter`** (10 methods): km <-> miles and Celsius <-> Fahrenheit, including known points (0 C = 32 F, 100 C = 212 F, -40 C = -40 F); negative distances and temperatures below absolute zero are rejected; converting there and back gives the original value.
- **`CurrencyConverter`** (5 methods): normal rates; rounding to 2 decimal places, including midpoints; zero amount; a rate of 0 or less and negative amounts are rejected.
- **`CalculatorConsole`** (6 methods): every menu option; asking again after a bad number; invalid menu choices; errors such as dividing by zero are shown without crashing; input ending suddenly; quitting.

### What is not tested, and why

- **`Program.cs`**: it only connects `CalculatorConsole` to the real console, so there is no logic to check.
- **The real console** (keyboard and screen): the tests use fake input and output instead. `Console` itself is part of .NET.
- **The visual formatting of the menu**: the tests check that the menu appears, not its exact wording or layout. Those tests would break on every small text change.
- **Unusual culture settings**: the app always uses `InvariantCulture`, so region settings should not matter. The tests check that `1,5` is rejected, but they are not run under different cultures.

### Why the menu is in `CalculatorConsole`

The menu used to be in `Program.cs` and called `Console` directly, so it could only be checked by hand. `CalculatorConsole` takes a `TextReader` and a `TextWriter` instead. The app passes in `Console.In` and `Console.Out`. The tests pass in a `StringReader` holding the "typed" text and a `StringWriter` that captures what is printed.

## Project structure

```
CalculatorUnitConverter.sln
src/
  CalculatorUnitConverter.Core/      # Pure logic, no Console calls
    Calculator.cs                    # Add, Subtract, Multiply, Divide (double)
    UnitConverter.cs                 # km <-> miles, C <-> F (double)
    CurrencyConverter.cs             # GHS -> USD (decimal)
  CalculatorUnitConverter.App/       # Console UI only
    Program.cs                       # Starts CalculatorConsole with the real console
    CalculatorConsole.cs             # Menu, input parsing, error messages
tests/
  CalculatorUnitConverter.Tests/     # xUnit tests, one class per class under test
    CalculatorTests.cs
    UnitConverterTests.cs
    CurrencyConverterTests.cs
    CalculatorConsoleTests.cs        # Runs the menu with fake input and output
.github/
  workflows/
    ci.yml                           # Builds and tests on GitHub Actions
```

### Why it's split this way

- **Core has no Console calls**, so its logic can be tested by calling methods and checking return values. Nothing needs to simulate typing.
- **The App only handles input and output.** It reads text, parses it, calls Core, and prints the result or error. Changing the UI (to a web or GUI app, say) would not change Core.
- **One class per job.** `Calculator`, `UnitConverter` and `CurrencyConverter` each do one thing, so each is small and easy to read.
- **Core reports problems by throwing exceptions** (`DivideByZeroException`, `ArgumentOutOfRangeException`, `OverflowException`). The App decides how to show them to the user.

## Assumptions

- **The exchange rate is GHS per 1 USD.** For example, `15.5` means 1 USD = 15.50 GHS, which is how the rate is usually quoted in Ghana. USD = GHS / rate.
- **USD results are rounded to 2 decimal places** with midpoint-away-from-zero rounding (0.125 -> 0.13), not banker's rounding.
- **`decimal` is used for currency** to avoid binary rounding errors with money. **`double` is used for units and arithmetic**, where tiny floating-point differences don't matter.
- **Numbers are parsed with `CultureInfo.InvariantCulture`**, so `.` is always the decimal separator whatever the machine's region settings are. `1,5` is rejected rather than read as 1.5.
- **Negative distances are rejected on purpose.** A distance is a length, and a length can't be less than zero, so a negative value is most likely a typing mistake. This may surprise you if you want to convert a signed change in position (e.g. -5 km). In that case, convert the positive value and add the minus sign yourself.
- **Temperatures below absolute zero (-273.15 C / -459.67 F) are rejected on purpose.** Nothing can be that cold, so the input must be a mistake. Other negative temperatures are fine, and so is absolute zero itself.
- **Negative GHS amounts are rejected**, because you can't exchange less than nothing.
- The mile is the international mile: exactly 1.609344 km.
- `NaN` and `Infinity` are not accepted as input. Arithmetic results too large for a `double` are reported as an overflow error instead of printing `Infinity`.

## Known limitations

- The exchange rate is not fetched live. It is typed in every time and not saved.
- Only GHS -> USD is supported, not USD -> GHS or other currencies.
- Each calculation takes two numbers. There is no expression parsing (e.g. `2 + 3 * 4`), no chaining from the previous result, and no history.
- Results are shown with up to 10 significant digits, so very precise `double` results are rounded for display. Very large or small values use E-notation.
- Thousands separators are allowed for GHS amounts (`1,000.50`) but not for other numbers.
- The UI is English-only.
- The overflow check only covers add, subtract, multiply and divide. Converting an extremely large distance or temperature (around 1.7E+308) prints `Infinity`.
- If input ends (Ctrl+Z / Ctrl+D, or piped input runs out), the app prints a goodbye message and exits.
