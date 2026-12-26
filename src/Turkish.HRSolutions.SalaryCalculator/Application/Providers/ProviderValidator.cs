using System.Collections.Immutable;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Providers;

/// <summary>
/// Refuses providers that a calculation cannot work with, before the first calculation.
/// </summary>
internal sealed class ProviderValidator(IYearParameterProvider yearProvider, ICalculationConstantsProvider constantsProvider)
{
    /// <exception cref="SalaryCalculatorConfigurationException">A provider has no usable data.</exception>
    public void ThrowIfInvalid()
    {
        // The embedded files are the same in every process, and a test checks them.
        if (yearProvider == YearParameterProvider.Embedded && constantsProvider == CalculationConstantsProvider.Embedded)
        {
            return;
        }

        IReadOnlyList<Error> errors = [.. yearProvider.LoadErrors, .. constantsProvider.LoadErrors, .. ParameterValidator.Check(ReadYears(), ReadConstants())];

        if (errors.Count > 0)
        {
            throw new SalaryCalculatorConfigurationException(
                "Salary calculator parameters are invalid: " + string.Join("; ", errors.Select(error => $"{error.Code}: {error.Message}")),
                errors,
                errors.FirstOrDefault(error => error.Exception is not null)?.Exception);
        }
    }

    private ImmutableArray<YearParameter> ReadYears() => yearProvider is YearParameterProvider file
        ? file.Years
        : [.. yearProvider.AvailableYears.Select(yearProvider.GetParameter).OfType<YearParameter>()];

    private ConstantParameters? ReadConstants() => constantsProvider is CalculationConstantsProvider file
        ? file.File
        : new ConstantParameters(
            ParameterValidator.FormatVersion,
            constantsProvider.Constants,
            [.. constantsProvider.AllEducationTypes],
            [.. DisabilityDegreeId.KnownDegrees.Select(constantsProvider.GetDisability).OfType<DisabilityConstant>()],
            [.. constantsProvider.AllEmployeeTypes],
            [.. constantsProvider.AllAgiOptions]);
}
