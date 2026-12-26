using Turkish.HRSolutions.SalaryCalculator.Application.Responses;

namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

// ═══════════════════════════════════════════════════════════════════════════════
// Success Response - wraps library YearlySalarySnapshot with warnings
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Successful calculation response.
/// Uses library types directly - no DTO mapping overhead.
/// </summary>
/// <param name="Data">The calculation result (library type).</param>
/// <param name="Warnings">Validation warnings (settings that were ignored).</param>
public sealed record CalculationResponse(YearlySalarySnapshot Data, IReadOnlyList<ApiWarning>? Warnings = null);
