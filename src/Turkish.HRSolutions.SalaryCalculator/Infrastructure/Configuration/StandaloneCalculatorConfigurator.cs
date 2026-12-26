using Turkish.HRSolutions.SalaryCalculator.Application.Configuration;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;

internal sealed class StandaloneCalculatorConfigurator : IStandaloneCalculatorConfigurator
{
    private IYearParameterProvider _yearProvider = YearParameterProvider.Embedded;
    private ICalculationConstantsProvider _constantsProvider = CalculationConstantsProvider.Embedded;

    /// <summary>
    /// Runs the configuration of the caller on top of the embedded parameters and returns the chosen providers.
    /// </summary>
    internal static (IYearParameterProvider YearProvider, ICalculationConstantsProvider ConstantsProvider) Apply(
        Action<IStandaloneCalculatorConfigurator>? configure)
    {
        var configurator = new StandaloneCalculatorConfigurator();
        configure?.Invoke(configurator);

        return configurator.Build();
    }

    /// <inheritdoc />
    public IStandaloneCalculatorConfigurator UseEmbeddedResources()
    {
        _yearProvider = YearParameterProvider.Embedded;
        _constantsProvider = CalculationConstantsProvider.Embedded;
        return this;
    }

    /// <summary>Explicit interface implementation for base interface.</summary>
    ISalaryCalculatorConfigurator ISalaryCalculatorConfigurator.UseEmbeddedResources() => UseEmbeddedResources();

    /// <inheritdoc />
    public IStandaloneCalculatorConfigurator UseFileSystem(string yearParametersPath, string calculationConstantsPath)
    {
        _yearProvider = YearParameterProvider.FromFile(yearParametersPath);
        _constantsProvider = CalculationConstantsProvider.FromFile(calculationConstantsPath);
        return this;
    }

    /// <summary>Explicit interface implementation for base interface.</summary>
    ISalaryCalculatorConfigurator ISalaryCalculatorConfigurator.UseFileSystem(string yearParametersPath, string calculationConstantsPath)
        => UseFileSystem(yearParametersPath, calculationConstantsPath);

    /// <inheritdoc />
    public IStandaloneCalculatorConfigurator WithCustomYearProvider(IYearParameterProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _yearProvider = provider;
        return this;
    }

    /// <inheritdoc />
    public IStandaloneCalculatorConfigurator WithCustomConstantsProvider(ICalculationConstantsProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _constantsProvider = provider;
        return this;
    }

    /// <summary>
    /// Builds and returns the configured provider(s).
    /// Internal for now, used by static entry point.
    /// </summary>
    internal (IYearParameterProvider YearProvider, ICalculationConstantsProvider ConstantsProvider) Build() => (_yearProvider, _constantsProvider);
}
