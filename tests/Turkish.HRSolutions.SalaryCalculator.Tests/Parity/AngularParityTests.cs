namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Angular parity tests using per-scenario CLI calls.
/// Each test calls the Angular calculator CLI and compares with .NET.
/// </summary>
[Explicit]
[Category("Parity")]
[Category("Angular")]
[ParallelLimiter<AngularParityParallelLimit>]
public sealed class AngularParityTests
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
        ArgumentNullException.ThrowIfNull(scenario);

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
            scenario.Input,
            angularResponse.Output!,
            dotNetResult.Value);

        await Assert.That(comparison.Passed)
            .IsTrue()
            .Because(ParityComparison.FormatFailure(comparison));
    }
}
