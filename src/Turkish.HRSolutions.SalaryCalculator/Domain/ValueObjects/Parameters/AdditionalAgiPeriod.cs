using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// Months in which AGI makes up a net wage that the tax brackets push below the net minimum wage.
/// </summary>
/// <param name="FirstMonth">The first month, for example 201610.</param>
/// <param name="LastMonth">The last month, for example 201612.</param>
/// <param name="NetWageFloor">
/// The net wage with AGI that the law names, or null when it is the net minimum wage of an unmarried employee without children in
/// the lowest bracket.
/// </param>
public sealed record AdditionalAgiPeriod(
    [property: JsonPropertyName("firstMonth")] int FirstMonth,
    [property: JsonPropertyName("lastMonth")] int LastMonth,
    [property: JsonPropertyName("netWageFloor")] decimal? NetWageFloor);
