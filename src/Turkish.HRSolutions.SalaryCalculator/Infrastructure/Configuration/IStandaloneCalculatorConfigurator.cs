using Turkish.HRSolutions.SalaryCalculator.Application.Configuration;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;

/// <summary>
/// Extended configurator interface for Standalone (non-DI) scenarios.
/// Allows passing pre-constructed instances.
/// </summary>
public interface IStandaloneCalculatorConfigurator : ISalaryCalculatorConfigurator
{
    /// <inheritdoc cref="ISalaryCalculatorConfigurator.UseEmbeddedResources"/>
    public new IStandaloneCalculatorConfigurator UseEmbeddedResources();

    /// <inheritdoc cref="ISalaryCalculatorConfigurator.UseFileSystem"/>
    public new IStandaloneCalculatorConfigurator UseFileSystem(string yearParametersPath, string calculationConstantsPath);

    /// <summary>
    /// Uses a specific instance for year parameters.
    /// </summary>
    public IStandaloneCalculatorConfigurator WithCustomYearProvider(IYearParameterProvider provider);

    /// <summary>
    /// Uses a specific instance for calculation constants.
    /// </summary>
    public IStandaloneCalculatorConfigurator WithCustomConstantsProvider(ICalculationConstantsProvider provider);
}
