using Turkish.HRSolutions.SalaryCalculator.Application.Validation;

namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Response containing all education types.
/// Uses library EducationTypeInfo directly.
/// </summary>
/// <param name="EducationTypes">List of education types.</param>
public sealed record EducationTypesResponse(IReadOnlyList<EducationTypeInfo> EducationTypes);
