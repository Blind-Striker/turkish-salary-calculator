namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

// ═══════════════════════════════════════════════════════════════════════════════
// API Request DTOs - Minimal types that map to library requests
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Monthly input for salary calculation.
/// </summary>
/// <param name="Month">Month number (1-12).</param>
/// <param name="Salary">Salary amount for this month.</param>
/// <param name="WorkedDays">Days worked (0-30, default 30).</param>
/// <param name="RnDDays">R&amp;D days worked (default 0).</param>
public sealed record MonthlyInputDto(int Month, decimal Salary, int WorkedDays = 30, int RnDDays = 0);
