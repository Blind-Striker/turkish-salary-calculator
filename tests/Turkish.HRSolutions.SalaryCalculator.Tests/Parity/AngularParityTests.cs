#pragma warning disable CA1707

using Microsoft.Extensions.DependencyInjection;
using TUnit.Core.Interfaces;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Angular parity tests using per-scenario CLI calls.
/// Each test calls the Angular calculator CLI and compares with .NET.
/// </summary>
[Explicit]
[Category("Parity")]
[Category("Angular")]
[ParallelLimiter<AngularParityParallelLimit>]
public class AngularParityTests
{
    /// <summary>
    /// Shared Angular calculator client (per test session).
    /// Handles npm install and initialization once.
    /// </summary>
    [ClassDataSource<AngularCalculatorClient>(Shared = SharedType.PerTestSession)]
    public required AngularCalculatorClient AngularClient { get; init; }

    /// <summary>
    /// Shared .NET calculator and providers (per test session).
    /// </summary>
    [ClassDataSource<DotNetCalculatorContext>(Shared = SharedType.PerTestSession)]
    public required DotNetCalculatorContext DotNet { get; init; }

    [Test]
    [MethodDataSource(typeof(ParityScenarios), nameof(ParityScenarios.GetAllScenarios))]
    [DisplayName("Parity: $scenario")]
    [Property("TestId", "$scenario.TestId")]
    public async Task Scenario_Should_Match_Angular(ParityScenario scenario)
    {
        // 1. Call Angular CLI
        var angularResponse = await AngularClient.CalculateAsync(scenario.Input).ConfigureAwait(false);

        await Assert.That(angularResponse.Success)
            .IsTrue()
            .Because("Angular CLI should succeed. Error: " + (angularResponse.Error?.Message ?? "none"));

        await Assert.That(angularResponse.Output)
            .IsNotNull()
            .Because("Angular CLI should return output");

        // 2. Calculate with .NET
        var dotNetResult = ParityComparison.Calculate(DotNet, scenario.Input);

        await Assert.That(dotNetResult.IsSuccess)
            .IsTrue()
            .Because(".NET calculation should succeed. Error: " + ParityComparison.FormatErrors(dotNetResult));

        // 3. Compare results
        var comparison = ParityComparison.Compare(
            scenario.TestId,
            scenario.Description,
            angularResponse.Output!,
            dotNetResult.Value);

        await Assert.That(comparison.Passed)
            .IsTrue()
            .Because(ParityComparison.FormatFailure(comparison));
    }

    [Test]
    [DisplayName("Record the Angular outputs")]
    public async Task Record_Should_Write_Every_Scenario_When_Asked()
    {
        var recorded = new List<RecordedScenario>();

        foreach (var scenario in ParityScenarios.GetAllScenarios().Select(create => create()))
        {
            var response = await AngularClient.CalculateAsync(scenario.Input).ConfigureAwait(false);
            await Assert.That(response.Success).IsTrue().Because(scenario.TestId + ": " + (response.Error?.Message ?? "no error"));
            recorded.Add(new RecordedScenario(scenario.TestId, scenario.Description, scenario.Input, response.Output!));
        }

        await AngularRecording.WriteAsync(recorded).ConfigureAwait(false);
    }
}

/// <summary>
/// Parallel limiter for Angular parity tests.
/// Limits concurrent CLI calls to avoid overwhelming the system.
/// </summary>
public sealed record AngularParityParallelLimit : IParallelLimit
{
    /// <summary>
    /// Gets the maximum number of concurrent tests.
    /// </summary>
    public int Limit => 8;
}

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
        services.AddSalaryCalculator();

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
