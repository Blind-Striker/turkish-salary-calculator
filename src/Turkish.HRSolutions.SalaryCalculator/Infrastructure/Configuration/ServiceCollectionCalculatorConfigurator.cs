using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Configuration;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;

internal sealed class ServiceCollectionCalculatorConfigurator(IServiceCollection services) : IServiceCollectionCalculatorConfigurator
{
    public IServiceCollection Services { get; } = services;

    /// <inheritdoc />
    public IServiceCollectionCalculatorConfigurator UseEmbeddedResources()
    {
        // Replace causes the last registration to win, effectively "configuring" the choice
        Services.Replace(ServiceDescriptor.Singleton<IYearParameterProvider>(YearParameterProvider.Embedded));
        Services.Replace(ServiceDescriptor.Singleton<ICalculationConstantsProvider>(CalculationConstantsProvider.Embedded));
        return this;
    }

    /// <inheritdoc />
    ISalaryCalculatorConfigurator ISalaryCalculatorConfigurator.UseEmbeddedResources() => UseEmbeddedResources();

    /// <inheritdoc />
    public IServiceCollectionCalculatorConfigurator UseFileSystem(string yearParametersPath, string calculationConstantsPath)
    {
        Services.Replace(ServiceDescriptor.Singleton<IYearParameterProvider>(YearParameterProvider.FromFile(yearParametersPath)));
        Services.Replace(ServiceDescriptor.Singleton<ICalculationConstantsProvider>(CalculationConstantsProvider.FromFile(calculationConstantsPath)));

        return this;
    }

    /// <inheritdoc />
    ISalaryCalculatorConfigurator ISalaryCalculatorConfigurator.UseFileSystem(string yearParametersPath, string calculationConstantsPath)
        => UseFileSystem(yearParametersPath, calculationConstantsPath);

    /// <inheritdoc />
    public IServiceCollectionCalculatorConfigurator WithCustomYearProvider<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TImplementation : class, IYearParameterProvider
    {
        Services.Replace(new ServiceDescriptor(typeof(IYearParameterProvider), typeof(TImplementation), lifetime));
        return this;
    }

    /// <inheritdoc />
    public IServiceCollectionCalculatorConfigurator WithCustomYearProvider(Func<IServiceProvider, IYearParameterProvider> factory,
        ServiceLifetime lifetime = ServiceLifetime.Singleton)
    {
        Services.Replace(new ServiceDescriptor(typeof(IYearParameterProvider), factory, lifetime));
        return this;
    }

    /// <inheritdoc />
    public IServiceCollectionCalculatorConfigurator WithCustomConstantsProvider<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TImplementation>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TImplementation : class, ICalculationConstantsProvider
    {
        Services.Replace(new ServiceDescriptor(typeof(ICalculationConstantsProvider), typeof(TImplementation), lifetime));
        return this;
    }

    /// <inheritdoc />
    public IServiceCollectionCalculatorConfigurator WithCustomConstantsProvider(Func<IServiceProvider, ICalculationConstantsProvider> factory,
        ServiceLifetime lifetime = ServiceLifetime.Singleton)
    {
        Services.Replace(new ServiceDescriptor(typeof(ICalculationConstantsProvider), factory, lifetime));
        return this;
    }
}
