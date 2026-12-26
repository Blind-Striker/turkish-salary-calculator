using BenchmarkDotNet.Attributes;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Performance.Tests;

/// <summary>
/// One year in each mode, for the simplest employee and for the one with the most rules.
/// </summary>
public class YearBenchmarks
{
    private readonly ISalaryCalculator _calculator = SalaryCalculatorBuilder.Create();
    private SalaryCalculationRequest _standard = null!;
    private SalaryCalculationRequest _researcher = null!;

    /// <summary>The calculation mode.</summary>
    [Params(CalculationMode.GrossToNet, CalculationMode.NetToGross, CalculationMode.TotalToGross)]
    public CalculationMode Mode { get; set; }

    /// <summary>Makes the requests, which are not part of the measurement, and refuses one that gives no result.</summary>
    [GlobalSetup]
    public void CreateRequests()
    {
        _standard = new SalaryCalculationRequest(Mode, 2026, MonthlyInput.Uniform(60_000m));
        _researcher = new SalaryCalculationRequest(
            Mode,
            2026,
            MonthlyInput.Uniform(150_000m, workedDays: 30, rndDays: 25),
            EmployeeTypeId.RnD5746,
            DisabilityDegreeId.Second,
            EmployerDiscount: EmployerSector.Other,
            RnD: RnDSettings.Doctorate());

        // A refused request would be measured as a very fast calculation.
        Standard().GetValueOrThrow();
        Researcher().GetValueOrThrow();
    }

    /// <summary>A standard employee.</summary>
    [Benchmark(Baseline = true)]
    public Result<YearlySalarySnapshot> Standard() => _calculator.Calculate(_standard);

    /// <summary>A disabled R&amp;D employee of law 5746 with the employer discount.</summary>
    [Benchmark]
    public Result<YearlySalarySnapshot> Researcher() => _calculator.Calculate(_researcher);
}
