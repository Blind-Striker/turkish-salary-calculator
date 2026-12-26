using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

public sealed record TestInput
{
    [JsonPropertyName("year")]
    public required int Year { get; init; }

    [JsonPropertyName("calculationMode")]
    public required string CalculationMode { get; init; }

    [JsonPropertyName("employeeTypeId")]
    public required int EmployeeTypeId { get; init; }

    /// <summary>
    /// Uniform salary amount (used if monthly arrays not provided).
    /// </summary>
    [JsonPropertyName("salaryAmount")]
    public required decimal SalaryAmount { get; init; }

    /// <summary>
    /// Uniform worked days (used if monthly arrays not provided).
    /// </summary>
    [JsonPropertyName("workedDays")]
    public required decimal WorkedDays { get; init; }

    /// <summary>
    /// Uniform R&amp;D days (used if monthly arrays not provided).
    /// </summary>
    [JsonPropertyName("researchAndDevelopmentWorkedDays")]
    public required decimal ResearchAndDevelopmentWorkedDays { get; init; }

    /// <summary>
    /// Per-month salary amounts for new hire scenarios. When provided, overrides <see cref="SalaryAmount"/>.
    /// </summary>
    [JsonPropertyName("monthlySalaryAmounts")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<decimal>? MonthlySalaryAmounts { get; init; }

    /// <summary>
    /// Per-month worked days for new hire scenarios. When provided, overrides <see cref="WorkedDays"/>.
    /// </summary>
    [JsonPropertyName("monthlyWorkedDays")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? MonthlyWorkedDays { get; init; }

    /// <summary>
    /// Per-month R&amp;D days for new hire scenarios. When provided, overrides <see cref="ResearchAndDevelopmentWorkedDays"/>.
    /// </summary>
    [JsonPropertyName("monthlyRnDDays")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<int>? MonthlyRnDDays { get; init; }

    [JsonPropertyName("disabilityDegree")]
    public required int DisabilityDegree { get; init; }

    [JsonPropertyName("agiRate")]
    public required decimal AgiRate { get; init; }

    [JsonPropertyName("educationExemptionRate")]
    public required decimal EducationExemptionRate { get; init; }

    [JsonPropertyName("isPensioner")]
    public required bool IsPensioner { get; init; }

    [JsonPropertyName("applyEmployerDiscount5746")]
    public required bool ApplyEmployerDiscount5746 { get; init; }

    [JsonPropertyName("isAgiIncludedNet")]
    public required bool IsAgiIncludedNet { get; init; }

    [JsonPropertyName("isAgiIncludedTax")]
    public required bool IsAgiIncludedTax { get; init; }

    [JsonPropertyName("applyMinWageTaxExemption")]
    public required bool ApplyMinWageTaxExemption { get; init; }

    [JsonPropertyName("isAgiCalculationEnabled")]
    public required bool IsAgiCalculationEnabled { get; init; }

    /// <summary>
    /// Returns true if this input uses per-month arrays (new hire scenario).
    /// </summary>
    [JsonIgnore]
    public bool HasMonthlyArrays => MonthlySalaryAmounts is not null
                                    || MonthlyWorkedDays is not null
                                    || MonthlyRnDDays is not null;
}
