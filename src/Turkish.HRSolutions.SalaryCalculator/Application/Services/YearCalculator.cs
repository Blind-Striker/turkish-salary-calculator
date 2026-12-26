using System.Collections.Immutable;
using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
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
    public static Result<YearlySalarySnapshot> Calculate(
        SalaryParameters source, in EmployeeYearlyParameters parameters, CalculationMode mode, IReadOnlyList<MonthlyInput> inputs)
    {
        var months = new MonthlyBreakdown[inputs.Count];
        var totals = default(RunningTotals);
        IReadOnlyList<TaxSlice> appliedSlices = [];
        var appliedRange = (First: 0, Count: 0);

        for (var i = 0; i < months.Length; i++)
        {
            var month = inputs[i].Month.Number;
            var payrollMonth = PayrollMonth.From(parameters.Year.Year, month);
            if (parameters.Year.FindMinGrossWage(month) is not { } minGrossWage
                || parameters.Constants.FindEmployer(payrollMonth) is not { } employer)
            {
                return Result<YearlySalarySnapshot>.Failure(
                    ErrorCode.CalculationFailed,
                    string.Create(CultureInfo.InvariantCulture, $"The parameters have no minimum wage or no employer rates for month {month} of {parameters.Year.Year}."));
            }

            // A month without salary is a month without work, whatever number of days came with it.
            var isWorked = inputs[i] is { Salary: > 0, WorkedDays: > 0 };
            var input = isWorked ? new MonthlySalary(inputs[i].Salary, inputs[i].WorkedDays, inputs[i].RnDDays) : default;
            EmployeeFigures employee = default;
            EmployerFigures employerFigures = default;

            if (isWorked
                && !new MonthCalculator(parameters, input, payrollMonth, minGrossWage, employer, totals).TryCalculate(mode, out employee, out employerFigures))
            {
                return Result<YearlySalarySnapshot>.Failure(ErrorCode.CalculationFailed, "Calculation failed.");
            }

            totals = new RunningTotals(
                totals.Salary + employee.GrossSalary,
                totals.IncomeTaxBase + employee.IncomeTaxBase,
                totals.MinWageIncomeTaxBase + CalcMinWageIncomeTaxBase(parameters, minGrossWage, employee.FullMonthGrossSalary));

            // Most months stay in the brackets of the month before, so they share its list.
            var range = (employee.IncomeTax.FirstSlice, employee.IncomeTax.SliceCount);
            if (range != appliedRange)
            {
                appliedSlices = ImmutableArray.Create(parameters.Year.TaxSlices, range.FirstSlice, range.SliceCount);
                appliedRange = range;
            }

            months[i] = SnapshotComposer.ComposeMonth(inputs[i].Month, input, employee, employerFigures, totals, appliedSlices);
        }

        return Result<YearlySalarySnapshot>.Success(SnapshotComposer.ComposeYear(source, parameters.Year.Year, months));
    }

    /// <summary>
    /// The tax base of a full month at the minimum wage, as the exemption sees it. A month without salary adds nothing.
    /// </summary>
    private static decimal CalcMinWageIncomeTaxBase(in EmployeeYearlyParameters parameters, MinGrossWage minGrossWage, decimal grossSalary)
        => CalcTaxBaseOfGivenGrossSalary(
            minGrossWage,
            parameters.StandardEmployeeType,
            parameters.Constants,
            Math.Min(minGrossWage.Amount, grossSalary),
            parameters.Constants.MonthDayCount,
            disabledIncomeTaxBase: 0m,
            isPensioner: false);
}
