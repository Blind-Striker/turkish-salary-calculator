using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// Information about a disability degree for metadata queries.
/// </summary>
/// <param name="Id">The disability degree identifier.</param>
/// <param name="Name">The display name.</param>
public sealed record DisabilityDegreeInfo(DisabilityDegreeId Id, string Name);
