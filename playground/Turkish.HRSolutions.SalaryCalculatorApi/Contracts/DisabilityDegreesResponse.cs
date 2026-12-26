using Turkish.HRSolutions.SalaryCalculator.Application.Validation;

namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Response containing all disability degrees.
/// Uses library DisabilityDegreeInfo directly.
/// </summary>
/// <param name="DisabilityDegrees">List of disability degrees.</param>
public sealed record DisabilityDegreesResponse(IReadOnlyList<DisabilityDegreeInfo> DisabilityDegrees);
