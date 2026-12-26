using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Requests;

/// <summary>
/// What a <see cref="MonthPlan"/> changes from a month on or in that month alone. Null keeps the value.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct MonthChange(MonthsOfYear Month, decimal? Salary, int? WorkedDays, int? RnDDays)
{
    public MonthlyInput ApplyTo(MonthlyInput input) => new(input.Month, Salary ?? input.Salary, WorkedDays ?? input.WorkedDays, RnDDays ?? input.RnDDays);
}
