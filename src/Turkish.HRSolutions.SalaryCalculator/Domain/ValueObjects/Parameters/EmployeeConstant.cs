using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The premium rates that the employee pays.
/// </summary>
/// <param name="SgkDeductionRate">The social security (SGK) premium.</param>
/// <param name="SgdpDeductionRate">The social security support premium (SGDP) of a working pensioner.</param>
/// <param name="UnemploymentInsuranceRate">The unemployment insurance premium.</param>
/// <param name="PensionerUnemploymentInsuranceRate">The unemployment insurance premium of a working pensioner.</param>
public sealed record EmployeeConstant(
    [property: JsonPropertyName("SGKDeductionRate")] decimal SgkDeductionRate,
    [property: JsonPropertyName("SGDPDeductionRate")] decimal SgdpDeductionRate,
    [property: JsonPropertyName("unemploymentInsuranceRate")] decimal UnemploymentInsuranceRate,
    [property: JsonPropertyName("pensionerUnemploymentInsuranceRate")] decimal PensionerUnemploymentInsuranceRate);
