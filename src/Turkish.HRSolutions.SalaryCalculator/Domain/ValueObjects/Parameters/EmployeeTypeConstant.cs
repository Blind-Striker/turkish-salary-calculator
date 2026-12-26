using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// An employee type and the rules that apply to it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Text">The display name in Turkish.</param>
/// <param name="Desc">A longer description in Turkish.</param>
/// <param name="Order">The position in a list.</param>
/// <param name="Show">Whether the type is offered for selection.</param>
/// <param name="FirstMonth">The first month in which the type exists, for example 201801, or null without a beginning.</param>
/// <param name="LastMonth">The last month in which the type exists, for example 202212, or null without an end.</param>
/// <param name="MinWorkedDays">The fewest worked days of a month in which the type applies.</param>
/// <param name="SgkApplicable">The employee pays the SGK premium.</param>
/// <param name="SgkMinWageBasedExemption">The premiums on the minimum wage are exempt (Law 7103, incentive 27103).</param>
/// <param name="SgkMinWageBased17103Exemption">The premiums are exempt on the wage up to the minimum wage divided by the total premium rate, so the exempt premiums add up to at most one minimum wage (incentive 17103).</param>
/// <param name="UnemploymentInsuranceApplicable">The employee pays the unemployment insurance premium.</param>
/// <param name="AgiApplicable">The minimum living allowance applies in years before 2022.</param>
/// <param name="IncomeTaxApplicable">The wage is subject to income tax.</param>
/// <param name="TaxMinWageBasedExemption">In years before 2022, the taxes on the minimum wage are left to the employer (incentives 17103 and 27103).</param>
/// <param name="ResearchAndDevelopmentTaxExemption">The taxes on R&amp;D days are left to the employer (Laws 4691 and 5746).</param>
/// <param name="StampTaxApplicable">The wage is subject to stamp tax.</param>
/// <param name="EmployerSgkApplicable">The employer pays the SGK premium.</param>
/// <param name="EmployerUnemploymentInsuranceApplicable">The employer pays the unemployment insurance premium.</param>
/// <param name="EmployerIncomeTaxApplicable">The employer pays the withheld income tax to the state.</param>
/// <param name="EmployerStampTaxApplicable">The employer pays the withheld stamp tax to the state.</param>
/// <param name="EmployerEducationIncomeTaxExemption">The income tax exemption depends on the education type (Law 5746).</param>
/// <param name="EmployerSgkShareTotalExemption">The state pays the employer's whole SGK premium (Law 6111).</param>
/// <param name="EmployerDiscountApplicable">The employer discount on the SGK premium (Law 5510, article 81) can be applied.</param>
/// <param name="Employer5746AdditionalDiscountApplicable">The state pays half of the employer's SGK premium for R&amp;D days.</param>
public sealed record EmployeeTypeConstant(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("desc")] string? Desc,
    [property: JsonPropertyName("order")] int Order,
    [property: JsonPropertyName("show")] bool Show,
    [property: JsonPropertyName("firstMonth")] int? FirstMonth,
    [property: JsonPropertyName("lastMonth")] int? LastMonth,
    [property: JsonPropertyName("minWorkedDays")] int MinWorkedDays,
    [property: JsonPropertyName("SGKApplicable")] bool SgkApplicable,
    [property: JsonPropertyName("SGKMinWageBasedExemption")] bool SgkMinWageBasedExemption,
    [property: JsonPropertyName("SGKMinWageBased17103Exemption")] bool SgkMinWageBased17103Exemption,
    [property: JsonPropertyName("unemploymentInsuranceApplicable")] bool UnemploymentInsuranceApplicable,
    [property: JsonPropertyName("AGIApplicable")] bool AgiApplicable,
    [property: JsonPropertyName("incomeTaxApplicable")] bool IncomeTaxApplicable,
    [property: JsonPropertyName("taxMinWageBasedExemption")] bool TaxMinWageBasedExemption,
    [property: JsonPropertyName("researchAndDevelopmentTaxExemption")] bool ResearchAndDevelopmentTaxExemption,
    [property: JsonPropertyName("stampTaxApplicable")] bool StampTaxApplicable,
    [property: JsonPropertyName("employerSGKApplicable")] bool EmployerSgkApplicable,
    [property: JsonPropertyName("employerUnemploymentInsuranceApplicable")] bool EmployerUnemploymentInsuranceApplicable,
    [property: JsonPropertyName("employerIncomeTaxApplicable")] bool EmployerIncomeTaxApplicable,
    [property: JsonPropertyName("employerStampTaxApplicable")] bool EmployerStampTaxApplicable,
    [property: JsonPropertyName("employerEducationIncomeTaxExemption")] bool EmployerEducationIncomeTaxExemption,
    [property: JsonPropertyName("employerSGKShareTotalExemption")] bool EmployerSgkShareTotalExemption,
    [property: JsonPropertyName("employerDiscountApplicable")] bool EmployerDiscountApplicable,
    [property: JsonPropertyName("employer5746AdditionalDiscountApplicable")] bool Employer5746AdditionalDiscountApplicable)
{
    /// <summary>The state supports this type, but not for a working pensioner (Law 4447, provisional articles 10, 19 and 21).</summary>
    internal bool IsHiringIncentive => EmployerSgkShareTotalExemption || SgkMinWageBasedExemption || SgkMinWageBased17103Exemption;

    internal bool ExistsIn(int payrollMonth) => !(payrollMonth < FirstMonth) && !(payrollMonth > LastMonth);

    internal bool ExistsInYear(int year) => !(PayrollMonth.From(year, 12) < FirstMonth) && !(PayrollMonth.From(year, 1) > LastMonth);
}
