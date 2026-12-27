namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Shorthand request for uniform salary (same amount all 12 months).
/// </summary>
/// <param name="Mode">Calculation mode: "gross-to-net", "net-to-gross", "total-to-gross".</param>
/// <param name="Year">Calculation year.</param>
/// <param name="Salary">Monthly salary amount (applied to all 12 months).</param>
/// <param name="WorkedDays">Days worked per month (default 30).</param>
/// <param name="RnDDays">R&amp;D days per month (default 0).</param>
/// <param name="EmployeeTypeId">Employee type ID (default 1/Standard).</param>
/// <param name="DisabilityDegreeId">Disability degree ID (default -1/None).</param>
/// <param name="IsPensioner">Whether employee is a pensioner.</param>
/// <param name="ApplyMinWageExemption">Apply min wage tax exemption (2022+).</param>
/// <param name="EmployerDiscount">Employer discount on the SGK premium: "manufacturing", "other", or null for none.</param>
/// <param name="Agi">AGI settings (for pre-2022).</param>
/// <param name="RnD">R&amp;D settings (for 5746 types).</param>
/// <param name="IsAgiIncludedInNet">For NET_TO_GROSS: whether desired net includes AGI.</param>
public sealed record UniformCalculationRequestDto(
    string Mode,
    int Year,
    decimal Salary,
    int WorkedDays = 30,
    int RnDDays = 0,
    int? EmployeeTypeId = null,
    int? DisabilityDegreeId = null,
    bool IsPensioner = false,
    bool ApplyMinWageExemption = true,
    string? EmployerDiscount = null,
    AgiSettingsDto? Agi = null,
    RnDSettingsDto? RnD = null,
    bool IsAgiIncludedInNet = false);
