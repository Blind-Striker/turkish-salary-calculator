using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// Information about an education type for metadata queries.
/// </summary>
/// <param name="Id">The education type identifier.</param>
/// <param name="Name">The display name.</param>
public sealed record EducationTypeInfo(EducationTypeId Id, string Name);
