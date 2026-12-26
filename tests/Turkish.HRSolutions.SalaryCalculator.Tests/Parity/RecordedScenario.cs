namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// One scenario with the output that the Angular calculator gave for it.
/// </summary>
public sealed record RecordedScenario(string TestId, string Description, TestInput Input, TestOutput Output)
{
    /// <inheritdoc />
    public override string ToString() => TestId;
}
