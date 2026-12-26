using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// One income tax bracket.
/// </summary>
/// <param name="Rate">The tax rate, for example 0.15.</param>
/// <param name="Ceil">The upper limit of the cumulative tax base, or null for the last bracket.</param>
public sealed record TaxSlice(
    [property: JsonPropertyName("rate")] decimal Rate,
    [property: JsonPropertyName("ceil")] decimal? Ceil);
