namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Response from Angular calculator CLI.
/// </summary>
public sealed record AngularCliResponse
{
    /// <summary>
    /// Gets or sets whether the calculation was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Gets or sets the input that was sent to the CLI.
    /// </summary>
    public TestInput? Input { get; set; }

    /// <summary>
    /// Gets or sets the calculation output.
    /// </summary>
    public TestOutput? Output { get; set; }

    /// <summary>
    /// Gets or sets the timestamp when the calculation was performed.
    /// </summary>
    public string? CalculatedAt { get; set; }

    /// <summary>
    /// Gets or sets error details if the calculation failed.
    /// </summary>
    public AngularCliError? Error { get; set; }

    /// <summary>
    /// Gets or sets elapsed time for the CLI call in milliseconds.
    /// </summary>
    public long ElapsedMs { get; set; }
}
