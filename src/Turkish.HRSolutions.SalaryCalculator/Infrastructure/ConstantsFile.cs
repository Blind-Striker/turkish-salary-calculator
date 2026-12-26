using System.Collections.Immutable;
using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// The content of <c>calculation-constants.json</c>: the format version, which belongs to the file, beside the data.
/// </summary>
internal sealed record ConstantsFile(
    [property: JsonPropertyName("formatVersion")] int FormatVersion,
    [property: JsonPropertyName("CALCULATION_CONSTANTS")] CalculationConstant CalculationConstants,
    [property: JsonPropertyName("EMPLOYEE_EDUCATION_TYPES")] ImmutableArray<EmployeeEducationTypeConstant> EducationTypes,
    [property: JsonPropertyName("DISABILITY_OPTIONS")] ImmutableArray<DisabilityConstant> DisabilityOptions,
    [property: JsonPropertyName("EMPLOYEE_TYPES")] ImmutableArray<EmployeeTypeConstant> EmployeeTypes,
    [property: JsonPropertyName("AGI_OPTIONS")] ImmutableArray<AgiConstant> AgiOptions)
{
    public static ConstantsFile From(int formatVersion, PayrollConstants constants)
        => new(formatVersion, constants.CalculationConstants, constants.EducationTypes, constants.DisabilityOptions, constants.EmployeeTypes, constants.AgiOptions);

    public PayrollConstants ToConstants() => new(CalculationConstants, EducationTypes, DisabilityOptions, EmployeeTypes, AgiOptions);
}
