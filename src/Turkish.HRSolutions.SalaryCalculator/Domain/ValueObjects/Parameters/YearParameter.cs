using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// What the law fixes for one calendar year.
/// </summary>
/// <param name="Year">The calendar year.</param>
/// <param name="MinGrossWages">The gross minimum wage periods of the year, latest first. A year with a raise in July has two.</param>
/// <param name="MinWageEmployeeTaxExemption">Whether the part of a wage up to the minimum wage is exempt from income and stamp tax (since 2022, instead of AGI).</param>
/// <param name="TaxSlices">The income tax brackets for wages, lowest first.</param>
/// <param name="DisabledMonthlyIncomeTaxDiscountBases">The monthly disability deduction for each degree.</param>
public sealed record YearParameter(
    [property: JsonPropertyName("year")] int Year,
    [property: JsonPropertyName("minGrossWages")] ImmutableArray<MinGrossWage> MinGrossWages,
    [property: JsonPropertyName("minWageEmployeeTaxExemption")] bool MinWageEmployeeTaxExemption,
    [property: JsonPropertyName("taxSlices")] ImmutableArray<TaxSlice> TaxSlices,
    [property: JsonPropertyName("disabledMonthlyIncomeTaxDiscountBases")] ImmutableArray<DisabledMonthlyIncomeTaxDiscountBase> DisabledMonthlyIncomeTaxDiscountBases)
{
    /// <summary>
    /// The minimum wage period that a month falls in, or null when no period covers the month.
    /// </summary>
    internal MinGrossWage? FindMinGrossWage(int month)
    {
        foreach (var minGrossWage in MinGrossWages)
        {
            if (month >= minGrossWage.StartMonth)
            {
                return minGrossWage;
            }
        }

        return null;
    }
}
