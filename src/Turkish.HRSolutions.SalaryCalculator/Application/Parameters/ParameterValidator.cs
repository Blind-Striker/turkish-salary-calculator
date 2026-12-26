using System.Collections.Immutable;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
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
    /// Returns every fault, or an empty list. Years that were never set and constants that are null could not be read; whoever
    /// read them has the reason.
    /// </summary>
    public static IReadOnlyList<Error> Check(ImmutableArray<YearParameter> years, ConstantParameters? constants)
    {
        var faults = new ParameterFaults();

        if (!years.IsDefault)
        {
            YearParameterValidator.Check(years.AsSpan(), faults);
        }

        if (constants is not null)
        {
            PayrollConstantsValidator.Check(constants, faults);
        }

        CheckReach(years.AsSpan(), (constants?.CalculationConstants?.Employer ?? default).AsSpan(), faults);

        return faults.Errors;
    }

    /// <summary>The employer rates have to start before the wages do.</summary>
    private static void CheckReach(ReadOnlySpan<YearParameter> years, ReadOnlySpan<EmployerConstant> employer, ParameterFaults faults)
    {
        if (employer is not [.., { } earliest])
        {
            return;
        }

        var firstMonth = int.MaxValue;

        foreach (var year in years)
        {
            if (year is not null && PayrollMonth.IsYear(year.Year))
            {
                firstMonth = Math.Min(firstMonth, PayrollMonth.From(year.Year, 1));
            }
        }

        var place = new ParameterPlace("CALCULATION_CONSTANTS.employer", employer.Length - 1);
        faults.Require(earliest.FirstMonth <= firstMonth, place, "must start no later than January of the first year", earliest.FirstMonth);
    }
}
