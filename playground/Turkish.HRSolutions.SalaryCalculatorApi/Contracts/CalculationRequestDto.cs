namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Unified salary calculation request.
/// </summary>
/// <param name="Mode">Calculation mode: "gross-to-net", "net-to-gross", "total-to-gross".</param>
/// <param name="Year">Calculation year (required).</param>
/// <param name="Months">Monthly inputs (12 months required).</param>
/// <param name="EmployeeTypeId">Employee type ID (default 1/Standard).</param>
/// <param name="DisabilityDegreeId">Disability degree ID (default -1/None).</param>
/// <param name="IsPensioner">Whether employee is a pensioner.</param>
/// <param name="ApplyMinWageExemption">Apply min wage tax exemption (2022+).</param>
/// <param name="Apply5746Discount">Apply 5746 SGK discount.</param>
/// <param name="Agi">AGI settings (for pre-2022).</param>
/// <param name="RnD">R&amp;D settings (for 5746 types).</param>
/// <param name="IsAgiIncludedInNet">For NET_TO_GROSS: whether desired net includes AGI.</param>
public sealed record CalculationRequestDto(
    string Mode,
    int Year,
    IReadOnlyList<MonthlyInputDto> Months,
    int? EmployeeTypeId = null,
    int? DisabilityDegreeId = null,
    bool IsPensioner = false,
    bool ApplyMinWageExemption = true,
    bool Apply5746Discount = false,
    AgiSettingsDto? Agi = null,
    RnDSettingsDto? RnD = null,
    bool IsAgiIncludedInNet = false);
