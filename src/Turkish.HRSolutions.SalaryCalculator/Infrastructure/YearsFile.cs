using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// The content of <c>year-constants.json</c>.
/// </summary>
/// <param name="FormatVersion">The version of the file format.</param>
/// <param name="Years">The parameters of each year.</param>
internal sealed record YearsFile(
    [property: JsonPropertyName("formatVersion")] int FormatVersion,
    [property: JsonPropertyName("yearParameters")] ImmutableArray<YearParameter> Years);
