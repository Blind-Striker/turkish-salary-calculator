using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Models;

/// <summary>
/// What the months since January add up to. The income tax brackets apply to these totals, not to a single month.
/// </summary>
/// <param name="Salary">The gross salaries.</param>
/// <param name="IncomeTaxBase">The income tax bases of the employee.</param>
/// <param name="MinWageIncomeTaxBase">The income tax bases that the minimum wage would have had.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct RunningTotals(decimal Salary, decimal IncomeTaxBase, decimal MinWageIncomeTaxBase);
