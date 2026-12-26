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

    /// <summary>
    /// 21.75 points minus the discount; the state pays half of the rest for R&amp;D days.
    /// </summary>
    [Test]
    [Arguments(null, 0.10875)]
    [Arguments(EmployerSector.Other, 0.09875)]
    [Arguments(EmployerSector.Manufacturing, 0.08375)]
    public async Task Calculate_Should_HalveWhatTheDiscountLeaves_When_EveryDayIsForRnD(EmployerSector? sector, decimal expectedRate)
    {
        var month = Calculator
            .UseGrossToNet
            .ForYear(2026)
            .WithEmployeeType(EmployeeTypeId.Teknokent4691)
            .WithEmployerDiscount(sector)
            .Calculate(MonthlyInput.Uniform(100_000m, workedDays: 30, rndDays: 30))
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(month.EmployerFinalSgkDeduction).IsEqualTo(100_000m * expectedRate);
    }

    [Test]
    public async Task Calculate_Should_LimitIncentive17103_By_TheRatesOfTheMonth()
    {
        // 33,030 / (14 % + 1 % + 21.75 % + 2 %) = 85,238.71 is the exempt base, and the employer pays 21.75 % on it.
        var month = Calculator
            .UseGrossToNet
            .ForYear(2026)
            .WithEmployeeType(EmployeeTypeId.Personnel17103)
            .Calculate(150_000m)
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(month.EmployerSgkExemption).IsEqualTo(18_539.42m).Within(0.01m);
    }

    [Test]
    [Arguments(1)]
    [Arguments(2)]
    [Arguments(15)]
    public async Task Calculate_Should_FindTheGrossOfADesiredNet_When_OnlyAFewDaysAreWorked(int workedDays)
    {
        var net = Calculator.UseGrossToNet.ForYear(2026).Calculate(MonthlyInput.Uniform(100_000m, workedDays)).Value.MonthlyBreakdowns[0].NetSalary;

        var month = Calculator.UseNetToGross.ForYear(2026).Calculate(MonthlyInput.Uniform(net * 30m / workedDays, workedDays)).Value.MonthlyBreakdowns[0];

        await Assert.That(month.NetSalary).IsEqualTo(net).Within(0.001m);
        await Assert.That(month.CalculatedGrossSalary).IsEqualTo(100_000m * workedDays / 30m).Within(0.01m);
    }
}
