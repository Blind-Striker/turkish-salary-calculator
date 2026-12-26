using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Providers;

/// <summary>
/// Refuses providers that a calculation cannot work with, before the first calculation.
/// </summary>
internal static class ProviderValidator
{
    private const int KnownEmployeeTypeCount = 10;

    /// <exception cref="SalaryCalculatorConfigurationException">A provider has no usable data.</exception>
    public static void ThrowIfInvalid(IYearParameterProvider yearProvider, ICalculationConstantsProvider constantsProvider)
    {
        // Providers without data have an error of their own only when loading did not already explain why.
        List<Error> errors = [.. yearProvider.LoadErrors, .. constantsProvider.LoadErrors];

        if (yearProvider is { LoadErrors.Count: 0, AvailableYears.Count: 0 })
        {
            errors.Add(Error.Configuration(ErrorCode.InvalidYearParameterProvider, "Year parameter provider has no available years."));
        }

        for (var id = 1; id <= KnownEmployeeTypeCount && constantsProvider.LoadErrors.Count == 0; id++)
        {
            if (constantsProvider.GetEmployeeType(id) is null)
            {
                errors.Add(Error.Configuration(
                    ErrorCode.MissingEmployeeTypeDefinition,
                    string.Create(CultureInfo.InvariantCulture, $"Employee type {id} is not defined in constants provider.")));
            }
        }

        if (errors.Count > 0)
        {
            throw new SalaryCalculatorConfigurationException(
                "Salary calculator providers are invalid: " + string.Join("; ", errors.Select(error => $"{error.Code}: {error.Message}")),
                errors.Find(error => error.Exception is not null)?.Exception);
        }
    }
}
