namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Information about an employee type for metadata queries.
/// </summary>
/// <param name="Id">The employee type identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Description">The description text.</param>
public sealed record EmployeeTypeInfo(EmployeeTypeId Id, string Name, string? Description);
