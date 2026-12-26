using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// A disability degree that can be selected.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Degree">The degree, 1 to 3, or -1 for none.</param>
/// <param name="Text">The display name in Turkish.</param>
public sealed record DisabilityConstant(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("degree")] int Degree,
    [property: JsonPropertyName("text")] string Text);
