using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using static Turkish.HRSolutions.SalaryCalculator.Domain.Services.CalculationFormulasDomainService;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Services;

/// <summary>
/// Calculates the months of a year in order and carries their running totals.
/// </summary>
internal static class YearCalculator
{
    public static Result<YearlySalarySnapshot> Calculate(in EmployeeYearlyParameters parameters, CalculationMode mode, IReadOnlyList<MonthlyInput> inputs)
    {
        var months = new MonthlyBreakdown[inputs.Count];
        var totals = default(RunningTotals);

        for (var i = 0; i < months.Length; i++)
        {
            var month = inputs[i].Month.Number;
            if (parameters.Year.FindMinGrossWage(month) is not { } minGrossWage)
            {
                return Result<YearlySalarySnapshot>.Failure(
                    ErrorCode.CalculationFailed,
                    string.Create(CultureInfo.InvariantCulture, $"Month number '{month}' is not valid for year '{parameters.Year.Year}'"));
            }

            var input = new MonthlySalary(inputs[i].Salary, inputs[i].WorkedDays, inputs[i].RnDDays);
            EmployeeFigures employee = default;
            EmployerFigures employer = default;

            if (input is { Amount: > 0, WorkedDays: > 0 }
                && !new MonthCalculator(parameters, input, minGrossWage, totals).TryCalculate(mode, out employee, out employer))
            {
                return Result<YearlySalarySnapshot>.Failure(ErrorCode.CalculationFailed, "Calculation failed.");
            }

            totals = new RunningTotals(
                totals.Salary + employee.GrossSalary,
                totals.IncomeTaxBase + employee.IncomeTaxBase,
                totals.MinWageIncomeTaxBase + CalcMinWageIncomeTaxBase(parameters, minGrossWage, employee.FullMonthGrossSalary));
            months[i] = SnapshotComposer.ComposeMonth(MonthsOfYear.AllMonths[i], input, employee, employer, totals, parameters.Year.TaxSlices);
        }

        return Result<YearlySalarySnapshot>.Success(SnapshotComposer.ComposeYear(parameters.Year.Year, months, parameters.Constants.MonthDayCount));
    }

    /// <summary>
    /// The tax base of a full month at the minimum wage. A month without work has no salary, but its disability deduction
    /// still counts, as in the Angular project.
    /// </summary>
    private static decimal CalcMinWageIncomeTaxBase(in EmployeeYearlyParameters parameters, MinGrossWage minGrossWage, decimal grossSalary)
        => CalcTaxBaseOfGivenGrossSalary(
            parameters.Year,
            minGrossWage,
            parameters.StandardEmployeeType,
            parameters.Constants,
            Math.Min(minGrossWage.Amount, grossSalary),
            parameters.Constants.MonthDayCount,
            parameters.DisabilityDegree,
            parameters.IsPensioner);
}
