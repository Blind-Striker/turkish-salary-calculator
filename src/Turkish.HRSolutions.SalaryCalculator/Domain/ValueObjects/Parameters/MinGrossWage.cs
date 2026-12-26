using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// A gross minimum wage and the month from which it applies.
/// </summary>
/// <param name="StartMonth">The first month of the period, 1 to 12.</param>
/// <param name="Amount">The monthly gross minimum wage in TRY.</param>
/// <param name="SgkCeil">The monthly ceiling of the social security base in TRY.</param>
public sealed record MinGrossWage(
    [property: JsonPropertyName("startMonth")] int StartMonth,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("SGKCeil")] decimal SgkCeil);
