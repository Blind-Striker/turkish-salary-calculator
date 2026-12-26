using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator.Application.Configuration;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;

/// <summary>
/// Extended configurator interface for Dependency Injection scenarios.
/// Allows specifying service lifetimes for custom providers.
/// </summary>
public interface IServiceCollectionCalculatorConfigurator : ISalaryCalculatorConfigurator
{
    /// <summary>
    /// Gets the service collection being configured.
    /// </summary>
    public IServiceCollection Services { get; }

    /// <inheritdoc cref="ISalaryCalculatorConfigurator.UseEmbeddedResources"/>
    public new IServiceCollectionCalculatorConfigurator UseEmbeddedResources();

    /// <inheritdoc cref="ISalaryCalculatorConfigurator.UseFileSystem"/>
    public new IServiceCollectionCalculatorConfigurator UseFileSystem(string yearParametersPath, string calculationConstantsPath);

    /// <summary>
    /// Registers a custom year parameter provider implementation.
    /// </summary>
    /// <typeparam name="TImplementation">The provider implementation type.</typeparam>
    /// <param name="lifetime">The service lifetime (default: Singleton).</param>
    public IServiceCollectionCalculatorConfigurator WithCustomYearProvider<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TImplementation : class, IYearParameterProvider;

    /// <summary>
    /// Registers a custom year parameter provider using a factory delegate.
    /// </summary>
    /// <param name="factory">Factory delegate for creating year parameter provider instances.</param>
    /// <param name="lifetime">The service lifetime (default: Singleton).</param>
    public IServiceCollectionCalculatorConfigurator WithCustomYearProvider(Func<IServiceProvider, IYearParameterProvider> factory,
        ServiceLifetime lifetime = ServiceLifetime.Singleton);

    /// <summary>
    /// Registers a custom calculation constants provider implementation.
    /// </summary>
    /// <typeparam name="TImplementation">The provider implementation type.</typeparam>
    /// <param name="lifetime">The service lifetime (default: Singleton).</param>
    public IServiceCollectionCalculatorConfigurator WithCustomConstantsProvider<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TImplementation : class, ICalculationConstantsProvider;

    /// <summary>
    /// Registers a custom calculation constants provider using a factory delegate.
    /// </summary>
    /// <param name="factory">Factory delegate for creating year parameter provider instances.</param>
    /// <param name="lifetime">The service lifetime (default: Singleton).</param>
    public IServiceCollectionCalculatorConfigurator WithCustomConstantsProvider(Func<IServiceProvider, ICalculationConstantsProvider> factory,
        ServiceLifetime lifetime = ServiceLifetime.Singleton);
}
