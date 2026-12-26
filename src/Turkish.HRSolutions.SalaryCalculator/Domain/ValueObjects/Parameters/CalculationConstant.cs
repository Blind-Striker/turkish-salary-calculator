using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The rates that the calculation applies to every year.
/// </summary>
/// <param name="MonthDayCount">The number of days in a payroll month, always 30.</param>
/// <param name="StampTaxRate">The stamp tax rate on wages.</param>
/// <param name="Employee">The premium rates that the employee pays.</param>
/// <param name="Employer">The premium rates that the employer pays.</param>
public sealed record CalculationConstant(
    [property: JsonPropertyName("monthDayCount")] int MonthDayCount,
    [property: JsonPropertyName("stampTaxRate")] decimal StampTaxRate,
    [property: JsonPropertyName("employee")] EmployeeConstant Employee,
    [property: JsonPropertyName("employer")] EmployerConstant Employer);
