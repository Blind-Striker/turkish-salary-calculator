using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The content of the year parameter file.
/// </summary>
/// <param name="FormatVersion">The version of the file format.</param>
/// <param name="Parameters">The parameters of each supported year.</param>
internal sealed record YearParameters(
    [property: JsonPropertyName("formatVersion")] int FormatVersion,
    [property: JsonPropertyName("yearParameters")] ImmutableArray<YearParameter> Parameters);
