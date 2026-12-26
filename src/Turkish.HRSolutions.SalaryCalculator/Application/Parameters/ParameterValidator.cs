using System.Collections.Immutable;
using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Refuses parameters, wherever they come from, that would give a wrong amount without a word.
/// </summary>
internal static class ParameterValidator
{
    /// <summary>The version of the two parameter files that this library reads.</summary>
    internal const int FormatVersion = 1;

    /// <summary>
    /// Adds every fault of the data. Years that were never set and constants that are null could not be read; their reader has
    /// added the reason.
    /// </summary>
    public static void Check(ImmutableArray<YearParameter> years, PayrollConstants? constants, ParameterFaults faults)
    {
        CheckYears(years, constants, faults);

        if (constants is not null)
        {
            PayrollConstantsValidator.Check(constants, faults);
        }
    }

    /// <summary>
    /// Adds every fault of the years, also those that show only beside the constants, which were checked before.
    /// </summary>
    public static void CheckYears(ImmutableArray<YearParameter> years, PayrollConstants? constants, ParameterFaults faults)
    {
        if (!years.IsDefault)
        {
            YearParameterValidator.Check(years.AsSpan(), faults);
        }

        CheckReach(years.AsSpan(), (constants?.CalculationConstants?.Employer ?? default).AsSpan(), faults);
    }

    /// <summary>The employer rates have to start before the wages do.</summary>
    private static void CheckReach(ReadOnlySpan<YearParameter> years, ReadOnlySpan<EmployerConstant> employer, ParameterFaults faults)
    {
        if (employer is not [.., { } earliest])
        {
            return;
        }

        foreach (var year in years)
        {
            if (year is not null && PayrollMonth.IsYear(year.Year) && earliest.FirstMonth > PayrollMonth.From(year.Year, 1))
            {
                faults.Add(
                    new ParameterPlace(YearParameterValidator.Years, year.Year, Property: "year"),
                    string.Create(CultureInfo.InvariantCulture, $"must not be before the first rates in CALCULATION_CONSTANTS.employer, which start in {earliest.FirstMonth}"),
                    year.Year.ToString(CultureInfo.InvariantCulture));
            }
        }
    }
}
