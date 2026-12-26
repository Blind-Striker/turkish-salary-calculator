using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator;
using Turkish.HRSolutions.SalaryCalculator.AotConsumer;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

// Uses the library as a native program does: every way to create a calculator, every mode, and the memory of one year.
// The exit code is the number of faults.
const long budgetInBytes = 6_500;

var years = Path.Combine(AppContext.BaseDirectory, "parameters", "year-constants.json");
var constants = Path.Combine(AppContext.BaseDirectory, "parameters", "calculation-constants.json");

(string Name, ISalaryCalculator Calculator)[] calculators =
[
    ("embedded", SalaryCalculatorBuilder.Create()),
    ("files", SalaryCalculatorBuilder.Create(config => config.UseFileSystem(years, constants))),
    ("injected", Inject(services => services.AddSalaryCalculator())),
    ("injected by type", Inject(services => services.AddSalaryCalculator(config => config.UseEmbeddedResources().WithCustomYearProvider<OwnYears>()))),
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

return faults;

static ISalaryCalculator Inject(Action<IServiceCollection> register)
{
    var services = new ServiceCollection();
    register(services);

    return services.BuildServiceProvider().GetRequiredService<ISalaryCalculator>();
}
