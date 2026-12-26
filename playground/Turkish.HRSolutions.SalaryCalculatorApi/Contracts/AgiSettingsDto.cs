namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// AGI (Minimum Living Allowance) settings for pre-2022 calculations.
/// </summary>
/// <param name="SpouseStatus">Spouse status: "unmarried", "spouse-working", "spouse-not-working".</param>
/// <param name="NumberOfChildren">Number of children (affects AGI rate).</param>
public sealed record AgiSettingsDto(string SpouseStatus = "unmarried", int NumberOfChildren = 0);
