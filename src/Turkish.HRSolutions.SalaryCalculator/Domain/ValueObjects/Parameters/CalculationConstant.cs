using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The premium and stamp tax rates. Rates that changed have one entry for each period.
/// </summary>
/// <param name="MonthDayCount">The number of days in a payroll month, always 30.</param>
/// <param name="StampTaxRate">The stamp tax rate on wages.</param>
/// <param name="Employee">The premium rates that the employee pays.</param>
/// <param name="Employer">The premium rates that the employer pays, latest period first.</param>
public sealed record CalculationConstant(
    [property: JsonPropertyName("monthDayCount")] int MonthDayCount,
    [property: JsonPropertyName("stampTaxRate")] decimal StampTaxRate,
    [property: JsonPropertyName("employee")] EmployeeConstant Employee,
    [property: JsonPropertyName("employer")] ImmutableArray<EmployerConstant> Employer)
{
    /// <summary>
    /// The employer rates of a month, or null when no period covers it.
    /// </summary>
    internal EmployerConstant? FindEmployer(int year, int month)
    {
        foreach (var employer in Employer)
        {
            if (year > employer.StartYear || (year == employer.StartYear && month >= employer.StartMonth))
            {
                return employer;
            }
        }

        return null;
    }
}
