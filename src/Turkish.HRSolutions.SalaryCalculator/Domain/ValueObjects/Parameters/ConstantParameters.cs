using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The content of the calculation constants file.
/// </summary>
/// <param name="CalculationConstants">The premium and tax rates.</param>
/// <param name="EmployeeEducationConstants">The education types of R&amp;D personnel.</param>
/// <param name="DisabilityConstants">The disability degrees.</param>
/// <param name="EmployeeTypeConstants">The employee types and the rules that apply to each.</param>
/// <param name="AgiConstants">The minimum living allowance rates for years before 2022.</param>
public sealed record ConstantParameters(
    [property: JsonPropertyName("CALCULATION_CONSTANTS")] CalculationConstant CalculationConstants,
    [property: JsonPropertyName("EMPLOYEE_EDUCATION_TYPES")] ImmutableList<EmployeeEducationTypeConstant> EmployeeEducationConstants,
    [property: JsonPropertyName("DISABILITY_OPTIONS")] ImmutableList<DisabilityConstant> DisabilityConstants,
    [property: JsonPropertyName("EMPLOYEE_TYPES")] ImmutableList<EmployeeTypeConstant> EmployeeTypeConstants,
    [property: JsonPropertyName("AGI_OPTIONS")] ImmutableList<AgiConstant> AgiConstants);
