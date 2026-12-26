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
internal sealed record ConstantParameters(
    [property: JsonPropertyName("CALCULATION_CONSTANTS")] CalculationConstant CalculationConstants,
    [property: JsonPropertyName("EMPLOYEE_EDUCATION_TYPES")] ImmutableList<EmployeeEducationTypeConstant> EmployeeEducationConstants,
    [property: JsonPropertyName("DISABILITY_OPTIONS")] ImmutableList<DisabilityConstant> DisabilityConstants,
    [property: JsonPropertyName("EMPLOYEE_TYPES")] ImmutableList<EmployeeTypeConstant> EmployeeTypeConstants,
    [property: JsonPropertyName("AGI_OPTIONS")] ImmutableList<AgiConstant> AgiConstants) : IJsonOnDeserialized
{
    /// <inheritdoc />
    void IJsonOnDeserialized.OnDeserialized()
    {
        ParameterList.Check(CalculationConstants.Employer, "employer", static period => period.FirstMonth);
        ParameterList.CheckPeriods(CalculationConstants.Employer, "employer", static period => period.FirstMonth);
        ParameterList.Check(CalculationConstants.AdditionalAgi, "additionalAgi", static period => period.FirstMonth);
        ParameterList.CheckMonth(CalculationConstants.TeknokentWagesExemptUntil, "teknokentWagesExemptUntil");
        ParameterList.Check(EmployeeEducationConstants, "EMPLOYEE_EDUCATION_TYPES", static type => type.Id);
        ParameterList.Check(DisabilityConstants, "DISABILITY_OPTIONS", static disability => disability.Degree);
        ParameterList.Check(EmployeeTypeConstants, "EMPLOYEE_TYPES", static type => type.Id);
        ParameterList.Check(AgiConstants, "AGI_OPTIONS", static option => option.Id);

        foreach (var period in CalculationConstants.AdditionalAgi)
        {
            ParameterList.CheckMonth(period.FirstMonth, "firstMonth of additionalAgi");
            ParameterList.CheckMonth(period.LastMonth, "lastMonth of additionalAgi");
        }

        foreach (var type in EmployeeTypeConstants)
        {
            ParameterList.CheckMonth(type.FirstMonth, "firstMonth");
            ParameterList.CheckMonth(type.LastMonth, "lastMonth");
        }
    }
}
