using System.Collections.Immutable;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The content of the year parameter file.
/// </summary>
/// <param name="Parameters">The parameters of each supported year.</param>
internal sealed record YearParameters([property: JsonPropertyName("yearParameters")] ImmutableList<YearParameter> Parameters) : IJsonOnDeserialized
{
    /// <inheritdoc />
    void IJsonOnDeserialized.OnDeserialized()
    {
        ParameterList.Check(Parameters, "yearParameters", static year => year.Year);

        foreach (var year in Parameters)
        {
            var suffix = string.Create(CultureInfo.InvariantCulture, $" of {year.Year}");

            ParameterList.Check(year.MinGrossWages, "minGrossWages" + suffix, static wage => wage.StartMonth);
            ParameterList.CheckNotEmpty(year.MinGrossWages, "minGrossWages" + suffix);
            ParameterList.Check(year.TaxSlices, "taxSlices" + suffix, static slice => slice.Ceil);
            ParameterList.CheckNotEmpty(year.TaxSlices, "taxSlices" + suffix);
            ParameterList.Check(year.DisabledMonthlyIncomeTaxDiscountBases, "disabledMonthlyIncomeTaxDiscountBases" + suffix, static deduction => deduction.Degree);

            if (!year.MinGrossWages.SequenceEqual(year.MinGrossWages.OrderByDescending(static wage => wage.StartMonth)))
            {
                throw new JsonException($"The list 'minGrossWages{suffix}' must start with the latest period.");
            }
        }
    }
}
