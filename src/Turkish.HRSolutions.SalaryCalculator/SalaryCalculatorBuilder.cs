using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Static entry point for the Turkish Salary Calculator.
/// Builds and configures calculator instances using the fluent configurator pattern.
/// </summary>
public static class SalaryCalculatorBuilder
{
    /// <summary>
    /// Creates and configures a new instance of the salary calculator service.
    /// </summary>
    /// <param name="configure">Optional configuration action.</param>
    /// <returns>An initialized ISalaryCalculator instance.</returns>
    /// <example>
    /// <code>
    /// // Default (Embedded)
    /// var calculator = SalaryCalculatorBuilder.Create();
    ///
    /// // Custom
    /// var calculator = SalaryCalculatorBuilder.Create(config =>
    ///     config.UseFileSystem("years.json", "constants.json"));
    /// </code>
    /// </example>
    /// <exception cref="SalaryCalculatorConfigurationException">Thrown if salary calculator providers are invalid.</exception>
    public static ISalaryCalculator Create(Action<IStandaloneCalculatorConfigurator>? configure = null)
    {
        var configurator = new StandaloneCalculatorConfigurator();
        configurator.UseEmbeddedResources();
        configure?.Invoke(configurator);

        var (yearProvider, constantsProvider) = configurator.Build();

        return Create(yearProvider, constantsProvider);
    }

    /// <summary>The one place that checks the providers and composes the service; dependency injection uses it too.</summary>
    internal static ISalaryCalculator Create(IYearParameterProvider yearProvider, ICalculationConstantsProvider constantsProvider)
    {
        ProviderValidator.ThrowIfInvalid(yearProvider, constantsProvider);

        return new SalaryCalculatorService(yearProvider, constantsProvider);
    }
}
