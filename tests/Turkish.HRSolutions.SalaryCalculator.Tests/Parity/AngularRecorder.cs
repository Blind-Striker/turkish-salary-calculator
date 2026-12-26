#pragma warning disable CA1707

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Writes the recording that <see cref="RecordedAngularTests"/> compares with. It stands apart from the live comparison,
/// so that no run of the comparison can replace its own baseline.
/// </summary>
[Explicit]
public class AngularRecorder
{
    [ClassDataSource<AngularCalculatorClient>(Shared = SharedType.PerTestSession)]
    public required AngularCalculatorClient AngularClient { get; init; }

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
