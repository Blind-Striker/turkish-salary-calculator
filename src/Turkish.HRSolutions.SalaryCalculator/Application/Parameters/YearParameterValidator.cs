using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// The rules about the wages, brackets and disability deductions of each year.
/// </summary>
internal static class YearParameterValidator
{
    internal const string Years = "yearParameters";

    private static readonly int[] DisabilityDegrees = [1, 2, 3];

    public static void Check(ReadOnlySpan<YearParameter> years, ParameterFaults faults)
    {
        if (!faults.RequireEntries(new ParameterPlace(Years), years))
        {
            return;
        }

        for (var i = 0; i < years.Length; i++)
        {
            var year = years[i];
            var place = new ParameterPlace(Years, year.Year);

            faults.Require(ParameterLookup.Find(years[..i], static other => other.Year, year.Year) is null, place.At("year"), "must not stand twice in the list", year.Year);
            faults.Require(PayrollMonth.IsYear(year.Year), place.At("year"), "must be from 2000 to 2100", year.Year);
            CheckMinGrossWages(place.In("minGrossWages"), year.MinGrossWages.AsSpan(), faults);
            CheckTaxSlices(place.In("taxSlices"), year.TaxSlices.AsSpan(), faults);
            CheckDisabilityDeductions(place.In("disabledMonthlyIncomeTaxDiscountBases"), year.DisabledMonthlyIncomeTaxDiscountBases.AsSpan(), faults);
        }
    }

    private static void CheckMinGrossWages(in ParameterPlace list, ReadOnlySpan<MinGrossWage> wages, ParameterFaults faults)
    {
        if (!faults.RequireEntries(list, wages))
        {
            return;
        }

        for (var i = 0; i < wages.Length; i++)
        {
            var wage = wages[i];
            var place = list.Entry(i);

            faults.Require(PayrollMonth.IsMonth(wage.StartMonth), place.At("startMonth"), "must be from 1 to 12", wage.StartMonth);
            faults.Require(i == 0 || wage.StartMonth < wages[i - 1].StartMonth, place.At("startMonth"), "must be before the month of the entry above it, because the latest period stands first", wage.StartMonth);
            faults.Require(wage.Amount > 0m, place.At("amount"), "must be above 0", wage.Amount);
            faults.Require(wage.SgkCeil >= wage.Amount, place.At("SGKCeil"), "must not be below the minimum wage", wage.SgkCeil);
        }

        faults.Require(wages[^1].StartMonth == 1, list.Entry(wages.Length - 1).At("startMonth"), "must be 1 in the last entry, because every month needs a minimum wage", wages[^1].StartMonth);
    }

    private static void CheckTaxSlices(in ParameterPlace list, ReadOnlySpan<TaxSlice> slices, ParameterFaults faults)
    {
        if (!faults.RequireEntries(list, slices))
        {
            return;
        }

        var limit = 0m;

        for (var i = 0; i < slices.Length; i++)
        {
            var slice = slices[i];
            var place = list.Entry(i);

            faults.RequireRate(place.At("rate"), slice.Rate);

            if (i == slices.Length - 1)
            {
                faults.Require(slice.Ceil is null, place.At("ceil"), "must be null in the last bracket", slice.Ceil);
            }
            else
            {
                faults.Require(slice.Ceil > limit, place.At("ceil"), "must be above the limit of the bracket before it", slice.Ceil);
                limit = slice.Ceil ?? limit;
            }
        }
    }

    private static void CheckDisabilityDeductions(in ParameterPlace list, ReadOnlySpan<DisabledMonthlyIncomeTaxDiscountBase> deductions, ParameterFaults faults)
    {
        if (!faults.RequireEntries(list, deductions))
        {
            return;
        }

        faults.RequireKeys(list, "degree", deductions, static deduction => deduction.Degree, DisabilityDegrees);

        for (var i = 0; i < deductions.Length; i++)
        {
            var place = list.Entry(i);

            faults.Require(deductions[i].Degree is >= 1 and <= 3, place.At("degree"), "must be from 1 to 3", deductions[i].Degree);
            faults.Require(deductions[i].Amount > 0m, place.At("amount"), "must be above 0", deductions[i].Amount);
        }
    }
}
