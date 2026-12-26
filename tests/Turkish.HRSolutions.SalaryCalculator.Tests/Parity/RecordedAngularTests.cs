namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Compares the library with the recorded Angular outputs. Needs neither Bun nor the submodule.
/// </summary>
public sealed class RecordedAngularTests
{
    [ClassDataSource<DotNetCalculatorContext>(Shared = SharedType.PerTestSession)]
    public required DotNetCalculatorContext DotNet { get; init; }

    [Test]
    [MethodDataSource(typeof(AngularRecording), nameof(AngularRecording.Scenarios))]
    [DisplayName("Recorded: $scenario")]
    public async Task Calculate_Should_Match_The_Recorded_Angular_Output(RecordedScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);

        var result = ParityComparison.Calculate(DotNet, scenario.Input);
        await Assert.That(result.IsSuccess).IsTrue().Because(ParityComparison.FormatErrors(result));

        var comparison = ParityComparison.Compare(scenario.TestId, scenario.Description, scenario.Input, scenario.Output, result.Value);

        await Assert.That(comparison.Passed).IsTrue().Because(ParityComparison.FormatFailure(comparison));
    }
}
