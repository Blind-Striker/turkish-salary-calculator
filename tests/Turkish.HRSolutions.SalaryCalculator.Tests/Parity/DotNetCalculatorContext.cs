using Microsoft.Extensions.DependencyInjection;
using TUnit.Core.Interfaces;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Context for .NET calculator services (shared per test session).
/// </summary>
public sealed class DotNetCalculatorContext : IAsyncInitializer, IAsyncDisposable
{
    private ServiceProvider? _serviceProvider;

    /// <summary>
    /// Gets the salary calculator instance.
    /// </summary>
    public ISalaryCalculator Calculator { get; private set; } = null!;

    /// <summary>
    /// Gets the calculation constants provider instance.
    /// </summary>
    public ICalculationConstantsProvider ConstantsProvider { get; private set; } = null!;

    /// <summary>
    /// Initializes the DI container and resolves services.
    /// </summary>
    public Task InitializeAsync()
    {
        var services = new ServiceCollection();
        services.AddSalaryCalculator(static config => config.UseEmbeddedResources().WithCustomConstantsProvider(static _ => new AngularConstantsProvider()));

        _serviceProvider = services.BuildServiceProvider();
        Calculator = _serviceProvider.GetRequiredService<ISalaryCalculator>();
        ConstantsProvider = _serviceProvider.GetRequiredService<ICalculationConstantsProvider>();

        return Task.CompletedTask;
    }

    /// <summary>
    /// Disposes the DI container.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_serviceProvider is not null)
        {
            await _serviceProvider.DisposeAsync();
        }
    }
}
