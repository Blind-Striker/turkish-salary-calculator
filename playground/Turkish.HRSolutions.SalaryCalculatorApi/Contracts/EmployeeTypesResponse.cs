using Turkish.HRSolutions.SalaryCalculator.Application.Validation;

namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Response containing all employee types.
/// Uses library EmployeeTypeInfo directly.
/// </summary>
/// <param name="EmployeeTypes">List of employee types.</param>
public sealed record EmployeeTypesResponse(IReadOnlyList<EmployeeTypeInfo> EmployeeTypes);
