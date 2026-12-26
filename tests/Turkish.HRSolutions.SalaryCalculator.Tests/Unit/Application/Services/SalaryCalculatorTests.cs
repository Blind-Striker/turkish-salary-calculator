using Turkish.HRSolutions.SalaryCalculator.Application.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Tests.Support;
using Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Providers;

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
        // 5,004 / (14 % + 1 % + 20.5 % + 2 %) = 13,344 is the exempt base, and the employer pays 20.5 % on it.
        var month = Calculator
            .UseGrossToNet
            .ForYear(2022)
            .WithEmployeeType(EmployeeTypeId.Personnel17103)
            .Calculate(30_000m)
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(month.EmployerSgkExemption).IsEqualTo(2_735.52m).Within(0.01m);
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

    /// <summary>
    /// Hired in July. A form that leaves 30 days beside a salary of zero describes the same year as one that enters zero days.
    /// </summary>
    [Test]
    [Arguments(0)]
    [Arguments(30)]
    public async Task Calculate_Should_CountNoDays_When_AMonthHasNoSalary(int enteredDays)
    {
        var months = MonthlyInput.FillForward((MonthsOfYear.January, 0m, enteredDays, 0), (MonthsOfYear.May, 60_000m, 30, 0)).Value;

        var year = Calculator.UseGrossToNet.ForYear(2026).Calculate(months).Value;

        await Assert.That(year.TotalWorkDays).IsEqualTo(240);
        await Assert.That(year.FirstHalfWorkedDays).IsEqualTo(60);
        await Assert.That(year.MonthlyBreakdowns[0].WorkedDays).IsEqualTo(0);

        // Two months of 74,250 TRY each: 21.75 % and 2 % premiums on 60,000 TRY.
        await Assert.That(year.FirstHalfTubitakAvgCost).IsEqualTo(74_250m);
    }

    [Test]
    public async Task Calculate_Should_CostNothing_When_TheSecondHalfIsNotWorked()
    {
        var months = MonthlyInput.FillForward((MonthsOfYear.January, 50_000m, 30, 0), (MonthsOfYear.July, 0m, 0, 0)).Value;

        var year = Calculator.UseGrossToNet.ForYear(2024).Calculate(months).Value;

        await Assert.That(year.FirstHalfWorkedDays).IsEqualTo(180);
        await Assert.That(year.FirstHalfEmployerTotalCost).IsEqualTo(year.EmployerTotalCost);
        await Assert.That(year.SecondHalfWorkedDays).IsEqualTo(0);
        await Assert.That(year.SecondHalfEmployerTotalCost).IsEqualTo(0m);
        await Assert.That(year.SecondHalfTubitakAvgCost).IsEqualTo(0m);
    }

    /// <summary>
    /// The additional AGI pays the same net wage for a range of gross wages. Of these the lowest one is the answer.
    /// </summary>
    [Test]
    public async Task Calculate_Should_FindTheLowestGross_When_SeveralGiveTheDesiredNet()
    {
        const decimal minimumWage2021 = 3_577.50m;
        var gross = Calculator.UseGrossToNet.ForYear(2021).WithAgi(agi => agi.Unmarried()).Calculate(minimumWage2021).Value;
        var months = gross.MonthlyBreakdowns.Select(month => new MonthlyInput(month.Month, month.FinalNetSalary));

        var back = Calculator.UseNetToGross.ForYear(2021).WithAgi(agi => agi.Unmarried()).WithAgiIncludedInNet().Calculate(months).Value;

        await Assert.That(back.MonthlyBreakdowns.Select(month => month.CalculatedGrossSalary).Distinct().Single()).IsEqualTo(minimumWage2021);
    }

    /// <summary>
    /// Premiums of 98 % leave almost nothing of the minimum wage, so a line through the first two points aims far outside every
    /// range. With 99 % in the first bracket and a stamp tax of 4.9 %, more gross means less net above the minimum wage. Then two
    /// gross wages give the same net, and one of them is below the minimum wage.
    /// </summary>
    [Test]
    [Arguments("$.CALCULATION_CONSTANTS.employee.SGKDeductionRate", "0.9810705876", "0.15", 250_000, false)]
    [Arguments("$.CALCULATION_CONSTANTS.stampTaxRate", "0.049", "0.99", 25_000, true)]
    public async Task Calculate_Should_Find_The_Gross_When_The_Rates_Of_A_File_Are_Extreme(string path, string rate, string firstBracketRate, decimal net, bool hasExemption)
    {
        using var years = await TemporaryFile.CreateAsync(ParameterJson.Change(ParameterJson.YearsFile, "$.yearParameters[0].taxSlices[0].rate", firstBracketRate));
        using var constants = await TemporaryFile.CreateAsync(ParameterJson.Change(ParameterJson.ConstantsFile, path, rate));
        var calculator = SalaryCalculatorBuilder.Create(config => config.UseFileSystem(years.Path, constants.Path));
        var months = MonthlyInput.FillForward((MonthsOfYear.January, net), (MonthsOfYear.February, 0m)).Value;

        var january = calculator.UseNetToGross.ForYear(2026).WithMinWageExemption(hasExemption).Calculate(months).Value.MonthlyBreakdowns[0];

        await Assert.That(january.NetSalary).IsEqualTo(net).Within(0.001m);
    }
}
