namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Error details from Angular calculator CLI.
/// </summary>
public sealed record AngularCliError
{
    /// <summary>
    /// Gets the error code.
    /// </summary>
    public required string Code { get; init; }

    /// <summary>
    /// Gets the error message.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// Gets additional error details.
    /// </summary>
    public IReadOnlyList<string>? Details { get; init; }
}
