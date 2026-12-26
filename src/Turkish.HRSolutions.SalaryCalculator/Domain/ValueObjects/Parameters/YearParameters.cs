using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The content of the year parameter file.
/// </summary>
/// <param name="Parameters">The parameters of each supported year.</param>
public sealed record YearParameters([property: JsonPropertyName("yearParameters")] ImmutableList<YearParameter> Parameters);
