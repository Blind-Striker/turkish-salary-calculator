namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Individual error detail.
/// </summary>
/// <param name="Code">Error code.</param>
/// <param name="Message">Error message.</param>
/// <param name="Field">Related field (if applicable).</param>
public sealed record ErrorDetail(string Code, string Message, string? Field = null);
