using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// The premium rates that the employer pays from a given month on, until the next period starts.
/// </summary>
/// <param name="StartYear">The year of the first month with these rates.</param>
/// <param name="StartMonth">The first month with these rates, 1 for January.</param>
/// <param name="SgkDeductionRate">The social security (SGK) premium, before any discount.</param>
/// <param name="SgdpDeductionRate">The social security support premium (SGDP) for a working pensioner.</param>
/// <param name="ManufacturingDiscount">The points that the employer discount (Law 5510, article 81) takes off the SGK premium in manufacturing.</param>
/// <param name="OtherSectorsDiscount">The points that the same discount takes off in every other sector.</param>
/// <param name="UnemploymentInsuranceRate">The unemployment insurance premium.</param>
/// <param name="PensionerUnemploymentInsuranceRate">The unemployment insurance premium for a working pensioner.</param>
/// <param name="Sgk5746AdditionalDiscount">The share of the remaining SGK premium that the state pays for R&amp;D days.</param>
/// <param name="RnDWageCap">
/// How many gross minimum wages of a monthly R&amp;D wage get the tax incentive of laws 4691 and 5746, or null without a limit (Law 7555).
/// </param>
public sealed record EmployerConstant(
    [property: JsonPropertyName("startYear")] int StartYear,
    [property: JsonPropertyName("startMonth")] int StartMonth,
    [property: JsonPropertyName("SGKDeductionRate")] decimal SgkDeductionRate,
    [property: JsonPropertyName("SGDPDeductionRate")] decimal SgdpDeductionRate,
    [property: JsonPropertyName("manufacturingDiscount")] decimal ManufacturingDiscount,
    [property: JsonPropertyName("otherSectorsDiscount")] decimal OtherSectorsDiscount,
    [property: JsonPropertyName("unemploymentInsuranceRate")] decimal UnemploymentInsuranceRate,
    [property: JsonPropertyName("pensionerUnemploymentInsuranceRate")] decimal PensionerUnemploymentInsuranceRate,
    [property: JsonPropertyName("SGK5746AdditionalDiscount")] decimal Sgk5746AdditionalDiscount,
    [property: JsonPropertyName("RnDWageCap")] decimal? RnDWageCap)
{
    /// <summary>
    /// The first month as one number, for example 202409, so that periods can be compared.
    /// </summary>
    internal int FirstMonth => PayrollMonth.From(StartYear, StartMonth);

    /// <summary>
    /// The points that the employer discount takes off, or zero when the employer does not use it.
    /// </summary>
    internal decimal Discount(EmployerSector? sector) => sector switch
    {
        EmployerSector.Manufacturing => ManufacturingDiscount,
        EmployerSector.Other => OtherSectorsDiscount,
        _ => 0m,
    };
}
