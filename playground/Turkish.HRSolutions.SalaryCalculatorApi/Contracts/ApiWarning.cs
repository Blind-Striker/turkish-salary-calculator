namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Warning information for API responses.
/// </summary>
/// <param name="Code">Warning code (e.g., "AgiNotApplicable").</param>
/// <param name="Message">Human-readable warning message.</param>
/// <param name="Field">Related field (if applicable).</param>
public sealed record ApiWarning(string Code, string Message, string? Field = null);
