using BenchmarkDotNet.Attributes;
using Testably.Abstractions;
using Turkish.HRSolutions.SalaryCalculator.Application.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Application.Validation;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Performance.Tests;

/// <summary>
/// What a caller does around a calculation: make a calculator, use the builder, enter something wrong, fill a form.
/// </summary>
public class EntryPointBenchmarks
{
    private static readonly RealFileSystem Files = new();

    private readonly ISalaryCalculator _calculator = SalaryCalculatorBuilder.Create();
    private readonly ISalaryCalculatorMetadata _metadata = SalaryCalculatorMetadataBuilder.Create();
    private readonly SalaryCalculationRequest _withAgi = new(
        CalculationMode.NetToGross, 2021, MonthlyInput.Uniform(6_000m), Agi: AgiSettings.MarriedSpouseNotWorking(2), IsAgiIncludedInNet: true);

    private readonly SalaryCalculationRequest _invalid = new(CalculationMode.GrossToNet, 1900, MonthlyInput.Uniform(-1m));
    private readonly YearParameter _nextYear = SalaryParameters.Embedded.Years[^1] with { Year = 2027 };
    private readonly string _yearsPath = Files.Path.Combine(AppContext.BaseDirectory, "year-constants.json");
    private readonly string _constantsPath = Files.Path.Combine(AppContext.BaseDirectory, "calculation-constants.json");

    /// <summary>A calculator with the embedded parameters, which the process has read before.</summary>
    [Benchmark]
    public ISalaryCalculator Create() => SalaryCalculatorBuilder.Create();

    /// <summary>A calculator that reads and checks two parameter files.</summary>
    [Benchmark]
    public ISalaryCalculator CreateFromFiles() => SalaryCalculatorBuilder.Create(SalaryParameters.FromFiles(_yearsPath, _constantsPath));

    /// <summary>A calculator with one more year on top of the embedded ones, which a scoped source pays for each web request.</summary>
    [Benchmark]
    public ISalaryCalculator CreateWithOneMoreYear() => SalaryCalculatorBuilder.Create(SalaryParameters.Embedded.WithYears([_nextYear]));

    /// <summary>The name of such parameters, which a scoped source pays when somebody reads or stores the revision of a result.</summary>
    [Benchmark]
    public string ReadRevision() => SalaryParameters.Embedded.WithYears([_nextYear]).Revision;

    /// <summary>The fluent way to a year.</summary>
    [Benchmark]
    public Result<YearlySalarySnapshot> Builder() => _calculator.UseGrossToNet.ForYear(2026).Calculate(60_000m);

    /// <summary>A year with AGI, whose net salary includes it.</summary>
    [Benchmark]
    public Result<YearlySalarySnapshot> NetWithAgi() => _calculator.Calculate(_withAgi);

    /// <summary>A request with thirteen errors.</summary>
    [Benchmark]
    public Result<YearlySalarySnapshot> Invalid() => _calculator.Calculate(_invalid);

    /// <summary>What a form asks before it is drawn.</summary>
    [Benchmark]
    public IReadOnlyList<EmployeeTypeInfo> EmployeeTypes() => _metadata.GetEmployeeTypes(2026);
}
