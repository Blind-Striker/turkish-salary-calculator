using System.Collections.Immutable;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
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

        var faults = new ParameterFaults();

        foreach (var error in yearProvider.LoadErrors.Concat(constantsProvider.LoadErrors))
        {
            faults.Add(error);
        }

        ParameterValidator.Check(ReadYears(), ReadConstants(), faults);
        faults.ThrowIfAny();
    }

    private ImmutableArray<YearParameter> ReadYears() => yearProvider is YearParameterProvider file
        ? file.Years
        : [.. yearProvider.AvailableYears.Select(yearProvider.GetParameter).OfType<YearParameter>()];

    private PayrollConstants? ReadConstants() => constantsProvider is CalculationConstantsProvider file
        ? file.File
        : new PayrollConstants(
            constantsProvider.Constants,
            [.. constantsProvider.AllEducationTypes],
            [.. DisabilityDegreeId.KnownDegrees.Select(constantsProvider.GetDisability).OfType<DisabilityConstant>()],
            [.. constantsProvider.AllEmployeeTypes],
            [.. constantsProvider.AllAgiOptions]);
}
