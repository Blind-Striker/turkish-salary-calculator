using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The premium and stamp tax rates. Rates that changed have one entry for each period.
/// </summary>
/// <param name="MonthDayCount">The number of days in a payroll month, always 30.</param>
/// <param name="StampTaxRate">The stamp tax rate on wages.</param>
/// <param name="AdditionalAgi">The months in which AGI makes up a net wage that the tax brackets push below the minimum wage.</param>
/// <param name="TeknokentWagesExemptUntil">The last month, for example 202101, in which the wage for R&amp;D days of law 4691 is free of tax for the employee, or null for never. Later the employer keeps the tax.</param>
/// <param name="Employee">The premium rates that the employee pays.</param>
/// <param name="Employer">The premium rates that the employer pays, latest period first.</param>
public sealed record CalculationConstant(
    [property: JsonPropertyName("monthDayCount")] int MonthDayCount,
    [property: JsonPropertyName("stampTaxRate")] decimal StampTaxRate,
    [property: JsonPropertyName("additionalAgi")] ImmutableArray<AdditionalAgiPeriod> AdditionalAgi,
    [property: JsonPropertyName("teknokentWagesExemptUntil")] int? TeknokentWagesExemptUntil,
    [property: JsonPropertyName("employee")] EmployeeConstant Employee,
    [property: JsonPropertyName("employer")] ImmutableArray<EmployerConstant> Employer)
{
    /// <summary>
    /// The rule for the additional AGI in a month, or null when there is none.
    /// </summary>
    internal AdditionalAgiPeriod? FindAdditionalAgi(int payrollMonth)
    {
        foreach (var period in AdditionalAgi)
        {
            if (payrollMonth >= period.FirstMonth && payrollMonth <= period.LastMonth)
            {
                return period;
            }
        }

        return null;
    }

    /// <summary>
    /// The employer rates of a month, or null when no period covers it.
    /// </summary>
    internal EmployerConstant? FindEmployer(int payrollMonth)
    {
        foreach (var employer in Employer)
        {
            if (payrollMonth >= employer.FirstMonth)
            {
                return employer;
            }
        }

        return null;
    }
}
