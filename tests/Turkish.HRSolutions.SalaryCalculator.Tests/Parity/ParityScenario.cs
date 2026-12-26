namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Represents a parity test scenario with input parameters.
/// </summary>
public sealed record ParityScenario
{
    /// <summary>
    /// Gets the unique test identifier.
    /// </summary>
    public required string TestId { get; init; }

    /// <summary>
    /// Gets the human-readable test description.
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Gets the calculation input parameters.
    /// </summary>
    public required TestInput Input { get; init; }

    /// <inheritdoc />
    public override string ToString() => TestId;
}
