using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Domain.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Services;

/// <summary>
/// Composes the response from the calculated figures.
/// </summary>
internal static class SnapshotComposer
{
    private const int MonthsInHalfYear = 6;

    public static MonthlyBreakdown ComposeMonth(
        MonthsOfYear month,
        in MonthlySalary input,
        in EmployeeFigures employee,
        in EmployerFigures employer,
        in RunningTotals totals,
        IReadOnlyList<TaxSlice> appliedTaxSlices) => new()
        {
            Month = month,
            WorkedDays = input.WorkedDays,
            ResearchAndDevelopmentWorkedDays = input.ResearchAndDevelopmentDays,
            CalculatedGrossSalary = employee.GrossSalary,
            SgkBase = employee.SgkBase,
            NetSalary = employee.NetSalary,
            EmployeeSgkDeduction = employee.SgkDeduction,
            EmployeeSgkExemption = employer.EmployeeSgkExemption,
            EmployeeUnemploymentInsuranceDeduction = employee.UnemploymentInsuranceDeduction,
            EmployeeUnemploymentInsuranceExemption = employer.EmployeeUnemploymentInsuranceExemption,
            IncomeTaxBase = employee.IncomeTaxBase,
            CumulativeIncomeTaxBase = totals.IncomeTaxBase,
            CumulativeSalary = totals.Salary,
            EmployeeIncomeTax = employee.IncomeTax.Amount,
            EmployeeIncomeTaxExemptionAmount = employee.IncomeTaxExemption,
            StampTax = employee.StampTax,
            EmployeeStampTaxExemption = employee.StampTaxExemption,
            EmployerStampTax = employer.StampTax,
            EmployerStampTaxExemption = employee.EmployerStampTaxExemption,
            AgiAmount = employee.AgiAmount,
            EmployerSgkDeduction = employer.SgkDeduction,
            EmployerSgkExemption = employer.SgkExemption,
            EmployerUnemploymentInsuranceDeduction = employer.UnemploymentInsuranceDeduction,
            EmployerUnemploymentInsuranceExemption = employer.UnemploymentInsuranceExemption,
            EmployerIncomeTaxExemptionAmount = employer.IncomeTaxExemption,
            AppliedTaxSlices = appliedTaxSlices,
        };

    /// <summary>
    /// Adds up the months. The caller hands the array over and does not change it afterwards.
    /// </summary>
    public static YearlySalarySnapshot ComposeYear(SalaryParameters parameters, int year, MonthlyBreakdown[] months)
    {
        var monthDayCount = parameters.Constants.CalculationConstants.MonthDayCount;
        var firstDays = CountWorkedDays(months.AsSpan(..MonthsInHalfYear));
        var secondDays = CountWorkedDays(months.AsSpan(MonthsInHalfYear..));
        var total = 0m;
        var firstCost = 0m;
        var secondCost = 0m;
        for (var i = 0; i < months.Length; i++)
        {
            var cost = months[i].EmployerTotalCost;
            // Keep the annual sum in month order, even when adding two halves would round differently.
            total += cost;
            if (i < MonthsInHalfYear)
            {
                firstCost += cost;
            }
            else
            {
                secondCost += cost;
            }
        }

        return new YearlySalarySnapshot
        {
            Year = year,
            Parameters = parameters,
            MonthlyBreakdowns = ImmutableCollectionsMarshal.AsImmutableArray(months),
            TotalWorkDays = Sum(months, static month => month.WorkedDays),
            TotalResearchAndDevelopmentWorkedDays = Sum(months, static month => month.ResearchAndDevelopmentWorkedDays),
            CalculatedGrossSalary = Sum(months, static month => month.CalculatedGrossSalary),
            EmployeeSgkDeduction = Sum(months, static month => month.EmployeeSgkDeduction),
            EmployeeSgkExemption = Sum(months, static month => month.EmployeeSgkExemption),
            EmployeeFinalSgkDeduction = Sum(months, static month => month.EmployeeFinalSgkDeduction),
            EmployeeUnemploymentInsuranceDeduction = Sum(months, static month => month.EmployeeUnemploymentInsuranceDeduction),
            EmployeeUnemploymentInsuranceExemption = Sum(months, static month => month.EmployeeUnemploymentInsuranceExemption),
            EmployeeIncomeTax = Sum(months, static month => month.EmployeeIncomeTax),
            EmployeeMinWageTaxExemptionAmount = Sum(months, static month => month.EmployeeMinWageTaxExemptionAmount),
            StampTax = Sum(months, static month => month.StampTax),
            EmployerStampTax = Sum(months, static month => month.EmployerStampTax),
            EmployerStampTaxExemption = Sum(months, static month => month.EmployerStampTaxExemption),
            TotalStampTaxExemption = Sum(months, static month => month.TotalStampTaxExemption),
            NetSalary = Sum(months, static month => month.NetSalary),
            AgiAmount = Sum(months, static month => month.AgiAmount),
            FinalNetSalary = Sum(months, static month => month.FinalNetSalary),
            EmployerSgkDeduction = Sum(months, static month => month.EmployerSgkDeduction),
            EmployerSgkExemption = Sum(months, static month => month.EmployerSgkExemption),
            EmployerTotalSgkCost = Sum(months, static month => month.EmployerTotalSgkCost),
            EmployerUnemploymentInsuranceDeduction = Sum(months, static month => month.EmployerUnemploymentInsuranceDeduction),
            EmployerUnemploymentInsuranceExemption = Sum(months, static month => month.EmployerUnemploymentInsuranceExemption),
            EmployerFinalIncomeTax = Sum(months, static month => month.EmployerFinalIncomeTax),
            EmployerIncomeTaxExemptionAmount = Sum(months, static month => month.EmployerIncomeTaxExemptionAmount),
            TotalSgkExemption = Sum(months, static month => month.TotalSgkExemption),
            EmployerTotalCost = total,
            FirstHalfWorkedDays = firstDays,
            FirstHalfEmployerTotalCost = firstCost,
            FirstHalfTubitakAvgCost = CalcTubitakAvgCost(firstCost, firstDays, monthDayCount),
            SecondHalfWorkedDays = secondDays,
            SecondHalfEmployerTotalCost = secondCost,
            SecondHalfTubitakAvgCost = CalcTubitakAvgCost(secondCost, secondDays, monthDayCount),
        };
    }

    /// <summary>
    /// The average monthly cost, scaled up to a half year without absence.
    /// </summary>
    private static decimal CalcTubitakAvgCost(decimal cost, int workedDays, int monthDayCount)
    {
        return workedDays == 0
            ? 0m
            : cost / MonthsInHalfYear * (monthDayCount * (decimal)MonthsInHalfYear / workedDays);
    }

    private static int CountWorkedDays(ReadOnlySpan<MonthlyBreakdown> months)
    {
        var workedDays = 0;
        foreach (var month in months)
        {
            workedDays += month.WorkedDays;
        }

        return workedDays;
    }

    private static decimal Sum(ReadOnlySpan<MonthlyBreakdown> months, Func<MonthlyBreakdown, decimal> amount)
    {
        var sum = 0m;
        foreach (var month in months)
        {
            sum += amount(month);
        }

        return sum;
    }
}
