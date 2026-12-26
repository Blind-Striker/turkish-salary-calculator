using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The premium rates that the employer pays.
/// </summary>
/// <param name="SgkDeductionRate">The social security (SGK) premium, before any discount.</param>
/// <param name="SgdpDeductionRate">The social security support premium (SGDP) for a working pensioner.</param>
/// <param name="EmployerDiscount5746">The points that the employer discount takes off the SGK premium.</param>
/// <param name="UnemploymentInsuranceRate">The unemployment insurance premium.</param>
/// <param name="PensionerUnemploymentInsuranceRate">The unemployment insurance premium for a working pensioner.</param>
/// <param name="Sgk5746AdditionalDiscount">The share of the remaining SGK premium that the state pays for R&amp;D days.</param>
public sealed record EmployerConstant(
    [property: JsonPropertyName("SGKDeductionRate")] decimal SgkDeductionRate,
    [property: JsonPropertyName("SGDPDeductionRate")] decimal SgdpDeductionRate,
    [property: JsonPropertyName("employerDiscount5746")] decimal EmployerDiscount5746,
    [property: JsonPropertyName("unemploymentInsuranceRate")] decimal UnemploymentInsuranceRate,
    [property: JsonPropertyName("pensionerUnemploymentInsuranceRate")] decimal PensionerUnemploymentInsuranceRate,
    [property: JsonPropertyName("SGK5746AdditionalDiscount")] decimal Sgk5746AdditionalDiscount);
