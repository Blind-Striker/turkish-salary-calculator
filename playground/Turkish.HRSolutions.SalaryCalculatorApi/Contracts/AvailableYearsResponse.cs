namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

// ═══════════════════════════════════════════════════════════════════════════════
// Metadata Responses - Most use library types directly
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Response containing all available calculation years.
/// </summary>
/// <param name="Years">List of available years in descending order.</param>
public sealed record AvailableYearsResponse(IReadOnlyList<int> Years);
