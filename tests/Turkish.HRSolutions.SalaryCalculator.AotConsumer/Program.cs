using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator;

// Uses the library as a native program does: calculators from every source, every mode, and the memory of one year.
// The exit code is the number of faults.
const long budgetInBytes = 6_000;

var years = Path.Combine(AppContext.BaseDirectory, "parameters", "year-constants.json");
var constants = Path.Combine(AppContext.BaseDirectory, "parameters", "calculation-constants.json");

(string Name, ISalaryCalculator Calculator)[] calculators =
[
    ("embedded", SalaryCalculatorBuilder.Create()),
    ("files", SalaryCalculatorBuilder.Create(SalaryParameters.FromFiles(years, constants))),
    ("one more file", SalaryCalculatorBuilder.Create(SalaryParameters.Embedded.WithYearsFromFile(years))),
    ("injected", Inject(services => services.AddSalaryCalculator())),
];

(CalculationMode Mode, decimal Amount, decimal ExpectedGross)[] cases =
[
    (CalculationMode.GrossToNet, 60_000m, 60_000m),
    (CalculationMode.NetToGross, 47_356.62m, 60_000m),
    (CalculationMode.TotalToGross, 74_250m, 60_000m),
];

var faults = 0;

foreach (var (name, calculator) in calculators)
{
    foreach (var (mode, amount, expectedGross) in cases)
    {
        var request = new SalaryCalculationRequest(mode, 2026, MonthlyInput.Uniform(amount));
        _ = calculator.Calculate(request);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var result = calculator.Calculate(request);
        var bytes = GC.GetAllocatedBytesForCurrentThread() - before;

        var gross = result.IsSuccess ? result.Value.MonthlyBreakdowns[0].CalculatedGrossSalary : 0m;
        var isRight = Math.Abs(gross - expectedGross) <= 0.01m && bytes <= budgetInBytes;
        faults += isRight ? 0 : 1;

        Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{(isRight ? "ok   " : "FAULT")} {name}, {mode}: gross {gross:F2}, {bytes} bytes"));
    }
}

// The fluent calls are generic over the direction, and a native program holds only the directions that it uses.
var fluentGross = calculators[0].Calculator.UseNetToGross().ForYear(2026).WithAgiIncludedInNet(false).Calculate(47_356.62m).Value.MonthlyBreakdowns[0].CalculatedGrossSalary;
var isFluentRight = Math.Abs(fluentGross - 60_000m) <= 0.01m;
faults += isFluentRight ? 0 : 1;
Console.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{(isFluentRight ? "ok   " : "FAULT")} fluent calls: gross {fluentGross:F2}"));

// The version comes from an attribute and the hash from JSON that is written, which a trimmed program can lose.
var embedded = SalaryParameters.Embedded.Revision;
var custom = SalaryParameters.FromFiles(years, constants).Revision;
var areNamed = embedded.StartsWith("embedded 0", StringComparison.Ordinal) && custom.Length == "custom 0123456789ab".Length;
faults += areNamed ? 0 : 1;
Console.WriteLine($"{(areNamed ? "ok   " : "FAULT")} revisions: {embedded}, {custom}");

return faults;

static ISalaryCalculator Inject(Action<IServiceCollection> register)
{
    var services = new ServiceCollection();
    register(services);

    return services.BuildServiceProvider().GetRequiredService<ISalaryCalculator>();
}
