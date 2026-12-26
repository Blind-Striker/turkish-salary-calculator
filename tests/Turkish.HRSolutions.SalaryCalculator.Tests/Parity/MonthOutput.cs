using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

public sealed record MonthOutput
{
    [JsonPropertyName("monthNumber")]
    public required int MonthNumber { get; init; }

    [JsonPropertyName("calculatedGrossSalary")]
    public required decimal CalculatedGrossSalary { get; init; }

    [JsonPropertyName("sgkBase")]
    public required decimal SgkBase { get; init; }

    [JsonPropertyName("incomeTaxBase")]
    public required decimal IncomeTaxBase { get; init; }

    [JsonPropertyName("cumulativeIncomeTaxBase")]
    public required decimal CumulativeIncomeTaxBase { get; init; }

    [JsonPropertyName("employeeSgkDeduction")]
    public required decimal EmployeeSgkDeduction { get; init; }

    [JsonPropertyName("employeeSgkExemption")]
    public required decimal EmployeeSgkExemption { get; init; }

    [JsonPropertyName("employeeFinalSgkDeduction")]
    public required decimal EmployeeFinalSgkDeduction { get; init; }

    [JsonPropertyName("employeeUnemploymentInsuranceDeduction")]
    public required decimal EmployeeUnemploymentInsuranceDeduction { get; init; }

    [JsonPropertyName("employeeUnemploymentInsuranceExemption")]
    public required decimal EmployeeUnemploymentInsuranceExemption { get; init; }

    [JsonPropertyName("employeeFinalUnemploymentInsuranceDeduction")]
    public required decimal EmployeeFinalUnemploymentInsuranceDeduction { get; init; }

    [JsonPropertyName("employeeIncomeTax")]
    public required decimal EmployeeIncomeTax { get; init; }

    [JsonPropertyName("employeeIncomeTaxExemption")]
    public required decimal EmployeeIncomeTaxExemption { get; init; }

    [JsonPropertyName("stampTax")]
    public required decimal StampTax { get; init; }

    [JsonPropertyName("employeeStampTaxExemption")]
    public required decimal EmployeeStampTaxExemption { get; init; }

    [JsonPropertyName("employerStampTaxExemption")]
    public required decimal EmployerStampTaxExemption { get; init; }

    [JsonPropertyName("totalStampTaxExemption")]
    public required decimal TotalStampTaxExemption { get; init; }

    [JsonPropertyName("employerStampTax")]
    public required decimal EmployerStampTax { get; init; }

    [JsonPropertyName("netSalary")]
    public required decimal NetSalary { get; init; }

    [JsonPropertyName("agiAmount")]
    public required decimal AgiAmount { get; init; }

    [JsonPropertyName("finalNetSalary")]
    public required decimal FinalNetSalary { get; init; }

    [JsonPropertyName("employerSgkDeduction")]
    public required decimal EmployerSgkDeduction { get; init; }

    [JsonPropertyName("employerSgkExemption")]
    public required decimal EmployerSgkExemption { get; init; }

    [JsonPropertyName("employerFinalSgkDeduction")]
    public required decimal EmployerFinalSgkDeduction { get; init; }

    [JsonPropertyName("employerUnemploymentInsuranceDeduction")]
    public required decimal EmployerUnemploymentInsuranceDeduction { get; init; }

    [JsonPropertyName("employerUnemploymentInsuranceExemption")]
    public required decimal EmployerUnemploymentInsuranceExemption { get; init; }

    [JsonPropertyName("employerFinalUnemploymentInsuranceDeduction")]
    public required decimal EmployerFinalUnemploymentInsuranceDeduction { get; init; }

    [JsonPropertyName("employerIncomeTaxExemption")]
    public required decimal EmployerIncomeTaxExemption { get; init; }

    [JsonPropertyName("employerFinalIncomeTax")]
    public required decimal EmployerFinalIncomeTax { get; init; }

    [JsonPropertyName("employerTotalSgkCost")]
    public required decimal EmployerTotalSgkCost { get; init; }

    [JsonPropertyName("employerTotalCost")]
    public required decimal EmployerTotalCost { get; init; }

    [JsonPropertyName("totalSgkExemption")]
    public required decimal TotalSgkExemption { get; init; }

    [JsonPropertyName("employeeMinWageTaxExemption")]
    public required decimal EmployeeMinWageTaxExemption { get; init; }
}
