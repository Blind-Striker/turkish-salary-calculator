using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// Everything that the law fixes for more than one calendar year: the rates by period, and the types that a payroll can name.
/// </summary>
/// <param name="CalculationConstants">The premium and stamp tax rates.</param>
/// <param name="EducationTypes">The education types of R&amp;D personnel.</param>
/// <param name="DisabilityOptions">The disability degrees.</param>
/// <param name="EmployeeTypes">The employee types and the rules that apply to each.</param>
/// <param name="AgiOptions">The minimum living allowance rates for years before 2022.</param>
public sealed record PayrollConstants(
    [property: JsonPropertyName("CALCULATION_CONSTANTS")] CalculationConstant CalculationConstants,
    [property: JsonPropertyName("EMPLOYEE_EDUCATION_TYPES")] ImmutableArray<EmployeeEducationTypeConstant> EducationTypes,
    [property: JsonPropertyName("DISABILITY_OPTIONS")] ImmutableArray<DisabilityConstant> DisabilityOptions,
    [property: JsonPropertyName("EMPLOYEE_TYPES")] ImmutableArray<EmployeeTypeConstant> EmployeeTypes,
    [property: JsonPropertyName("AGI_OPTIONS")] ImmutableArray<AgiConstant> AgiOptions);
