using System.Globalization;
using TUnit.Assertions.Enums;
using Turkish.HRSolutions.SalaryCalculator.Application.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Responses;

/// <summary>
/// Tests for the yearly totals and averages. The recorded scenarios compare the monthly amounts.
/// </summary>
public sealed class YearlySalarySnapshotTests
{
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    /// <summary>Works from March to June, with a half month in June, and from September on.</summary>
    private static readonly YearlySalarySnapshot PartialYear = Calculate(month => month.Number switch
    {
        <= 2 or 7 or 8 => new MonthlyInput(month, 0m, 0),
        6 => new MonthlyInput(month, 100_000m, 15),
        _ => new MonthlyInput(month, 100_000m),
    });

    /// <summary>The same months for an R&amp;D employee and for an incentive with AGI, so that every amount occurs somewhere.</summary>
    private static readonly YearlySalarySnapshot[] Samples =
    [
        PartialYear,
        Calculate(2024, EmployeeTypeId.RnD5746, agi: null),
        Calculate(2020, EmployeeTypeId.Personnel27103, AgiSettings.Default),
    ];

    [Test]
    [MethodDataSource(nameof(Totals))]
    [DisplayName("Total: $name")]
    public async Task Total_Should_Be_The_Sum_Of_The_Months(
        string name,
        Func<YearlySalarySnapshot, decimal> total,
        Func<YearlySalarySnapshot, decimal> average,
        Func<MonthlyBreakdown, decimal> amount)
    {
        ArgumentNullException.ThrowIfNull(total);
        ArgumentNullException.ThrowIfNull(average);

        foreach (var year in Samples)
        {
            var expected = year.MonthlyBreakdowns.Sum(amount);

            await Assert.That(total(year)).IsEqualTo(expected).Because(name);
            await Assert.That(average(year)).IsEqualTo(expected / 8).Because(name + " is averaged over the eight months with a salary");
        }

        await Assert.That(Samples.Select(total).Where(sum => sum != 0m)).IsNotEmpty().Because(name + " must occur in a sample");
    }

    public static IEnumerable<Func<(string Name, Func<YearlySalarySnapshot, decimal> Total, Func<YearlySalarySnapshot, decimal> Average, Func<MonthlyBreakdown, decimal> Amount)>> Totals()
    {
        yield return () => ("worked days", y => y.TotalWorkDays, y => y.AvgWorkDays, m => m.WorkedDays);
        yield return () => ("R&D days", y => y.TotalResearchAndDevelopmentWorkedDays, y => y.AvgResearchAndDevelopmentWorkedDays, m => m.ResearchAndDevelopmentWorkedDays);
        yield return () => ("gross", y => y.CalculatedGrossSalary, y => y.AvgCalculatedGrossSalary, m => m.CalculatedGrossSalary);
        yield return () => ("employee SGK", y => y.EmployeeSgkDeduction, y => y.AvgEmployeeSgkDeduction, m => m.EmployeeSgkDeduction);
        yield return () => ("employee SGK exemption", y => y.EmployeeSgkExemption, y => y.AvgEmployeeSgkExemption, m => m.EmployeeSgkExemption);
        yield return () => ("employee final SGK", y => y.EmployeeFinalSgkDeduction, y => y.AvgEmployeeFinalSgkDeduction, m => m.EmployeeFinalSgkDeduction);
        yield return () => ("employee unemployment", y => y.EmployeeUnemploymentInsuranceDeduction, y => y.AvgEmployeeUnemploymentInsuranceDeduction, m => m.EmployeeUnemploymentInsuranceDeduction);
        yield return () => ("employee unemployment exemption", y => y.EmployeeUnemploymentInsuranceExemption, y => y.AvgEmployeeUnemploymentInsuranceExemption, m => m.EmployeeUnemploymentInsuranceExemption);
        yield return () => ("income tax", y => y.EmployeeIncomeTax, y => y.AvgEmployeeIncomeTax, m => m.EmployeeIncomeTax);
        yield return () => ("minimum wage exemption", y => y.EmployeeMinWageTaxExemptionAmount, y => y.AvgEmployeeMinWageTaxExemptionAmount, m => m.EmployeeMinWageTaxExemptionAmount);
        yield return () => ("stamp tax", y => y.StampTax, y => y.AvgStampTax, m => m.StampTax);
        yield return () => ("employer stamp tax", y => y.EmployerStampTax, y => y.AvgEmployerStampTax, m => m.EmployerStampTax);
        yield return () => ("employer stamp tax exemption", y => y.EmployerStampTaxExemption, y => y.AvgEmployerStampTaxExemption, m => m.EmployerStampTaxExemption);
        yield return () => ("stamp tax exemption", y => y.TotalStampTaxExemption, y => y.AvgTotalStampTaxExemption, m => m.TotalStampTaxExemption);
        yield return () => ("net", y => y.NetSalary, y => y.AvgNetSalary, m => m.NetSalary);
        yield return () => ("AGI", y => y.AgiAmount, y => y.AvgAgiAmount, m => m.AgiAmount);
        yield return () => ("final net", y => y.FinalNetSalary, y => y.AvgFinalNetSalary, m => m.FinalNetSalary);
        yield return () => ("employer SGK", y => y.EmployerSgkDeduction, y => y.AvgEmployerSgkDeduction, m => m.EmployerSgkDeduction);
        yield return () => ("employer SGK exemption", y => y.EmployerSgkExemption, y => y.AvgEmployerSgkExemption, m => m.EmployerSgkExemption);
        yield return () => ("SGK cost", y => y.EmployerTotalSgkCost, y => y.AvgEmployerTotalSgkCost, m => m.EmployerTotalSgkCost);
        yield return () => ("employer unemployment", y => y.EmployerUnemploymentInsuranceDeduction, y => y.AvgEmployerUnemploymentInsuranceDeduction, m => m.EmployerUnemploymentInsuranceDeduction);
        yield return () => ("employer unemployment exemption", y => y.EmployerUnemploymentInsuranceExemption, y => y.AvgEmployerUnemploymentInsuranceExemption, m => m.EmployerUnemploymentInsuranceExemption);
        yield return () => ("employer income tax", y => y.EmployerFinalIncomeTax, y => y.AvgEmployerFinalIncomeTax, m => m.EmployerFinalIncomeTax);
        yield return () => ("employer income tax exemption", y => y.EmployerIncomeTaxExemptionAmount, y => y.AvgEmployerIncomeTaxExemptionAmount, m => m.EmployerIncomeTaxExemptionAmount);
        yield return () => ("SGK exemption", y => y.TotalSgkExemption, y => y.AvgTotalSgkExemption, m => m.TotalSgkExemption);
        yield return () => ("employer cost", y => y.EmployerTotalCost, y => y.AvgEmployerTotalCost, m => m.EmployerTotalCost);
    }

    [Test]
    public async Task Months_Should_Carry_The_Input_And_The_Sum_Since_January()
    {
        var june = Samples[1].MonthlyBreakdowns[5];

        await Assert.That(june.WorkedDays).IsEqualTo(15);
        await Assert.That(june.ResearchAndDevelopmentWorkedDays).IsEqualTo(10);
        await Assert.That(june.CumulativeSalary).IsEqualTo(350_000m);
    }

    [Test]
    public async Task Half_Years_Should_Count_Only_Their_Own_Months()
    {
        var firstHalfCost = PartialYear.MonthlyBreakdowns.Take(6).Sum(month => month.EmployerTotalCost);
        var secondHalfCost = PartialYear.MonthlyBreakdowns.Skip(6).Sum(month => month.EmployerTotalCost);

        await Assert.That(PartialYear.FirstHalfWorkedDays).IsEqualTo(105);
        await Assert.That(PartialYear.FirstHalfEmployerTotalCost).IsEqualTo(firstHalfCost);
        await Assert.That(PartialYear.FirstHalfEmployerAvgTotalCostSkipNonWorked).IsEqualTo(firstHalfCost / 4);
        await Assert.That(PartialYear.FirstHalfEmployerAvgTotalCostIncludeNonWorked).IsEqualTo(firstHalfCost / 6);
        await Assert.That(PartialYear.FirstHalfTubitakAvgCost).IsEqualTo(firstHalfCost / 6 * (180m / 105));

        await Assert.That(PartialYear.SecondHalfWorkedDays).IsEqualTo(120);
        await Assert.That(PartialYear.SecondHalfEmployerTotalCost).IsEqualTo(secondHalfCost);
        await Assert.That(PartialYear.SecondHalfEmployerAvgTotalCostSkipNonWorked).IsEqualTo(secondHalfCost / 4);
        await Assert.That(PartialYear.SecondHalfEmployerAvgTotalCostIncludeNonWorked).IsEqualTo(secondHalfCost / 6);
        await Assert.That(PartialYear.SecondHalfTubitakAvgCost).IsEqualTo(secondHalfCost / 6 * (180m / 120));
    }

    [Test]
    public async Task Half_Year_Without_Work_Should_Be_Zero()
    {
        var year = Calculate(month => month.Number <= 6 ? new MonthlyInput(month, 50_000m) : new MonthlyInput(month, 0m, 0));

        await Assert.That(year.FirstHalfEmployerTotalCost).IsGreaterThan(0m);
        await Assert.That(year.SecondHalfWorkedDays).IsEqualTo(0);
        await Assert.That(year.SecondHalfEmployerTotalCost).IsEqualTo(0m);
        await Assert.That(year.SecondHalfEmployerAvgTotalCostSkipNonWorked).IsEqualTo(0m);
        await Assert.That(year.SecondHalfTubitakAvgCost).IsEqualTo(0m);
    }

    [Test]
    public async Task MonthlyBreakdowns_Should_Be_In_Calendar_Order()
    {
        await Assert.That(PartialYear.Year).IsEqualTo(2024);
        await Assert.That(PartialYear.MonthlyBreakdowns.Select(month => month.Month)).IsEquivalentTo(MonthsOfYear.AllMonths, CollectionOrdering.Matching);
    }

    [Test]
    public async Task AppliedTaxSlices_Should_Be_The_Brackets_That_The_Month_Reaches()
    {
        // 85,000 TRY of tax base a month: February passes 110,000 TRY, March 230,000 TRY and November 870,000 TRY.
        var year = Calculate(month => new MonthlyInput(month, 100_000m));

        await Assert.That(Rates(year, 0)).IsEqualTo("0.15");
        await Assert.That(Rates(year, 1)).IsEqualTo("0.15 0.2");
        await Assert.That(Rates(year, 2)).IsEqualTo("0.2 0.27");
        await Assert.That(Rates(year, 10)).IsEqualTo("0.27 0.35");
        await Assert.That(Rates(year, 11)).IsEqualTo("0.35");
        await Assert.That(Rates(PartialYear, 0)).IsEmpty();
    }

    [Test]
    public async Task Collections_Should_Refuse_Changes()
    {
        await Assert.That(((IList<MonthlyBreakdown>)PartialYear.MonthlyBreakdowns).IsReadOnly).IsTrue();
        await Assert.That(PartialYear.MonthlyBreakdowns).IsNotAssignableTo<MonthlyBreakdown[]>();
    }

    [Test]
    public async Task Calculate_Should_Name_The_Parameters_It_Used()
    {
        var parameters = SalaryParameters.Embedded.WithYears([SalaryParameters.Embedded.Years[^1] with { Year = 2027 }]);

        var custom = SalaryCalculatorBuilder.Create(parameters).UseGrossToNet.ForYear(2027).Calculate(60_000m).Value;

        await Assert.That(PartialYear.ParameterRevision).IsEqualTo(SalaryParameters.Embedded.Revision);
        await Assert.That(custom.ParameterRevision).StartsWith("custom ");
        await Assert.That(custom.ParameterRevision).IsSameReferenceAs(parameters.Revision);
        await Assert.That((custom with { ParameterRevision = "archived" }).ParameterRevision).IsEqualTo("archived");
    }

    private static string Rates(YearlySalarySnapshot year, int month)
        => string.Join(' ', year.MonthlyBreakdowns[month].AppliedTaxSlices.Select(slice => slice.Rate.ToString(CultureInfo.InvariantCulture)));

    private static YearlySalarySnapshot Calculate(int year, EmployeeTypeId employeeType, AgiSettings? agi)
    {
        var months = PartialYear.MonthlyBreakdowns.Select(month => new MonthlyInput(
            month.Month, month.WorkedDays == 0 ? 0m : 100_000m, month.WorkedDays, employeeType == EmployeeTypeId.RnD5746 ? month.WorkedDays * 2 / 3 : 0));

        return Calculator.Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, year, [.. months], employeeType, Agi: agi)).Value;
    }

    private static YearlySalarySnapshot Calculate(Func<MonthsOfYear, MonthlyInput> input)
        => Calculator.UseGrossToNet.ForYear(2024).Calculate(MonthsOfYear.AllMonths.Select(input)).Value;
}
