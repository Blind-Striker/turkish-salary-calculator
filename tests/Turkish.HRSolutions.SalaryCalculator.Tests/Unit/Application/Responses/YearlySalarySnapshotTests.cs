using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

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

    [Test]
    [MethodDataSource(nameof(Totals))]
    [DisplayName("Total: $name")]
    public async Task Total_Should_Be_The_Sum_Of_The_Months(string name, decimal total, decimal average, Func<MonthlyBreakdown, decimal> amount)
    {
        var expected = PartialYear.MonthlyBreakdowns.Sum(amount);

        await Assert.That(total).IsEqualTo(expected).Because(name);
        await Assert.That(average).IsEqualTo(expected / 8).Because(name + " is averaged over the eight months with a salary");
    }

    public static IEnumerable<Func<(string Name, decimal Total, decimal Average, Func<MonthlyBreakdown, decimal> Amount)>> Totals()
    {
        var year = PartialYear;

        yield return () => ("worked days", year.TotalWorkDays, year.AvgWorkDays, m => m.WorkedDays);
        yield return () => ("R&D days", year.TotalResearchAndDevelopmentWorkedDays, year.AvgResearchAndDevelopmentWorkedDays, m => m.ResearchAndDevelopmentWorkedDays);
        yield return () => ("gross", year.CalculatedGrossSalary, year.AvgCalculatedGrossSalary, m => m.CalculatedGrossSalary);
        yield return () => ("employee SGK", year.EmployeeSgkDeduction, year.AvgEmployeeSgkDeduction, m => m.EmployeeSgkDeduction);
        yield return () => ("employee SGK exemption", year.EmployeeSgkExemption, year.AvgEmployeeSgkExemption, m => m.EmployeeSgkExemption);
        yield return () => ("employee final SGK", year.EmployeeFinalSgkDeduction, year.AvgEmployeeFinalSgkDeduction, m => m.EmployeeFinalSgkDeduction);
        yield return () => ("employee unemployment", year.EmployeeUnemploymentInsuranceDeduction, year.AvgEmployeeUnemploymentInsuranceDeduction, m => m.EmployeeUnemploymentInsuranceDeduction);
        yield return () => ("employee unemployment exemption", year.EmployeeUnemploymentInsuranceExemption, year.AvgEmployeeUnemploymentInsuranceExemption, m => m.EmployeeUnemploymentInsuranceExemption);
        yield return () => ("income tax", year.EmployeeIncomeTax, year.AvgEmployeeIncomeTax, m => m.EmployeeIncomeTax);
        yield return () => ("minimum wage exemption", year.EmployeeMinWageTaxExemptionAmount, year.AvgEmployeeMinWageTaxExemptionAmount, m => m.EmployeeMinWageTaxExemptionAmount);
        yield return () => ("stamp tax", year.StampTax, year.AvgStampTax, m => m.StampTax);
        yield return () => ("employer stamp tax", year.EmployerStampTax, year.AvgEmployerStampTax, m => m.EmployerStampTax);
        yield return () => ("employer stamp tax exemption", year.EmployerStampTaxExemption, year.AvgEmployerStampTaxExemption, m => m.EmployerStampTaxExemption);
        yield return () => ("stamp tax exemption", year.TotalStampTaxExemption, year.AvgTotalStampTaxExemption, m => m.TotalStampTaxExemption);
        yield return () => ("net", year.NetSalary, year.AvgNetSalary, m => m.NetSalary);
        yield return () => ("AGI", year.AgiAmount, year.AvgAgiAmount, m => m.AgiAmount);
        yield return () => ("final net", year.FinalNetSalary, year.AvgFinalNetSalary, m => m.FinalNetSalary);
        yield return () => ("employer SGK", year.EmployerSgkDeduction, year.AvgEmployerSgkDeduction, m => m.EmployerSgkDeduction);
        yield return () => ("employer SGK exemption", year.EmployerSgkExemption, year.AvgEmployerSgkExemption, m => m.EmployerSgkExemption);
        yield return () => ("SGK cost", year.EmployerTotalSgkCost, year.AvgEmployerTotalSgkCost, m => m.EmployerTotalSgkCost);
        yield return () => ("employer unemployment", year.EmployerUnemploymentInsuranceDeduction, year.AvgEmployerUnemploymentInsuranceDeduction, m => m.EmployerUnemploymentInsuranceDeduction);
        yield return () => ("employer unemployment exemption", year.EmployerUnemploymentInsuranceExemption, year.AvgEmployerUnemploymentInsuranceExemption, m => m.EmployerUnemploymentInsuranceExemption);
        yield return () => ("employer income tax", year.EmployerFinalIncomeTax, year.AvgEmployerFinalIncomeTax, m => m.EmployerFinalIncomeTax);
        yield return () => ("employer income tax exemption", year.EmployerIncomeTaxExemptionAmount, year.AvgEmployerIncomeTaxExemptionAmount, m => m.EmployerIncomeTaxExemptionAmount);
        yield return () => ("SGK exemption", year.TotalSgkExemption, year.AvgTotalSgkExemption, m => m.TotalSgkExemption);
        yield return () => ("employer cost", year.EmployerTotalCost, year.AvgEmployerTotalCost, m => m.EmployerTotalCost);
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
        await Assert.That(PartialYear.MonthlyBreakdowns.Select(month => month.Month).SequenceEqual(MonthsOfYear.AllMonths)).IsTrue();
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

    private static string Rates(YearlySalarySnapshot year, int month)
        => string.Join(' ', year.MonthlyBreakdowns[month].AppliedTaxSlices.Select(slice => slice.Rate.ToString(CultureInfo.InvariantCulture)));

    private static YearlySalarySnapshot Calculate(Func<MonthsOfYear, MonthlyInput> input)
        => Calculator.UseGrossToNet.ForYear(2024).Calculate(MonthsOfYear.AllMonths.Select(input)).Value;
}
