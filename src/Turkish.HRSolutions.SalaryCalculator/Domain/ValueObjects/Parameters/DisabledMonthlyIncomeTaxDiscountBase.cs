using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The amount that a disabled employee deducts from the monthly income tax base.
/// </summary>
/// <param name="Degree">The disability degree, 1 to 3.</param>
/// <param name="Amount">The monthly deduction in TRY.</param>
public sealed record DisabledMonthlyIncomeTaxDiscountBase(
    [property: JsonPropertyName("degree")] int Degree,
    [property: JsonPropertyName("amount")] decimal Amount);
