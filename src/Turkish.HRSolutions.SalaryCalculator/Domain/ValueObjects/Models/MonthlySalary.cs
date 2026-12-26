using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;

/// <summary>
/// What the caller entered for one month. The calculation mode decides whether the amount is gross, net or total cost.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct MonthlySalary(decimal Amount, int WorkedDays, int ResearchAndDevelopmentDays);
