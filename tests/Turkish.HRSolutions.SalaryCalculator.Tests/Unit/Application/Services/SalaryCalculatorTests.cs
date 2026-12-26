using Turkish.HRSolutions.SalaryCalculator.Application.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Services;

/// <summary>
/// Rules that no recorded scenario and no public calculator covers.
/// </summary>
public sealed class SalaryCalculatorTests
{
    private const decimal MinimumWage2026 = 33_030m;

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    [Arguments(CalculationMode.GrossToNet)]
    [Arguments(CalculationMode.NetToGross)]
    [Arguments(CalculationMode.TotalToGross)]
    public async Task Calculate_Should_RaiseTheGross_To_TheMinimumWage(CalculationMode mode)
    {
        var year = Calculator.Calculate(new SalaryCalculationRequest(mode, 2026, MonthlyInput.Uniform(10_000m))).Value;

        await Assert.That(year.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(MinimumWage2026);
    }

    [Test]
    public async Task Calculate_Should_PayNothing_When_NoDayIsWorked()
    {
        var year = Calculator.UseGrossToNet.ForYear(2026).Calculate(MonthlyInput.Uniform(60_000m, workedDays: 0)).Value;

        await Assert.That(year.EmployerTotalCost).IsEqualTo(0m);
        await Assert.That(year.NetSalary).IsEqualTo(0m);
    }

    [Test]
    public async Task Calculate_Should_CostWhatWasEntered_When_AgiIsPaidToo()
    {
        var year = Calculator.UseTotalToGross.ForYear(2020).WithAgi(agi => agi.SpouseNotWorking().WithChildren(2)).Calculate(10_000m).Value;

        await Assert.That(year.MonthlyBreakdowns[0].AgiAmount).IsGreaterThan(0m);
        await Assert.That(year.MonthlyBreakdowns[0].EmployerTotalCost).IsEqualTo(10_000m).Within(0.001m);
    }

    [Test]
    public async Task Calculate_Should_ExemptHalfTheTax_When_AnIncentiveBefore2022HasHalfAMonth()
    {
        // The income tax of the minimum wage of 2020: (2,943 - 15 %) x 15 % = 375.2325.
        const decimal fullMonth = 375.2325m;

        var month = Calculator
            .UseGrossToNet
            .ForYear(2020)
            .WithEmployeeType(EmployeeTypeId.Personnel27103)
            .Calculate(MonthlyInput.Uniform(10_000m, workedDays: 15))
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(month.EmployerIncomeTaxExemptionAmount).IsEqualTo(fullMonth / 2).Within(0.001m);
    }

    [Test]
    public async Task AsPensioner_Should_LeaveTheSettingOff_When_False()
    {
        var request = Calculator.UseGrossToNet.ForYear(2026).AsPensioner(false).Build(MonthlyInput.Uniform(60_000m));

        await Assert.That(request.IsPensioner).IsFalse();
    }
}
