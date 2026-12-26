namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

// ═══════════════════════════════════════════════════════════════════════════════
// Error Response - RFC 7807 Problem Details
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Error response following RFC 7807 Problem Details.
/// </summary>
/// <param name="Type">Error type URI.</param>
/// <param name="Title">Short error title.</param>
/// <param name="Status">HTTP status code.</param>
/// <param name="Detail">Detailed error message.</param>
/// <param name="Errors">List of individual errors.</param>
public sealed record ErrorResponse(
    string Type,
    string Title,
    int Status,
    string? Detail = null,
    IReadOnlyList<ErrorDetail>? Errors = null);
