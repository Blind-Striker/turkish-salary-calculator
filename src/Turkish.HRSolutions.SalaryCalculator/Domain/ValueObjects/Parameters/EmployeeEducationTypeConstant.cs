using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// An education type of R&amp;D personnel and its income tax exemption.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Text">The display name in Turkish.</param>
/// <param name="ExemptionRate">The share of the income tax that the employer keeps.</param>
public sealed record EmployeeEducationTypeConstant(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("exemptionRate")] decimal ExemptionRate);
