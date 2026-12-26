using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

public sealed record TotalsOutput
{
    [JsonPropertyName("calculatedGrossSalary")]
    public required decimal CalculatedGrossSalary { get; init; }

    [JsonPropertyName("netSalary")]
    public required decimal NetSalary { get; init; }

    [JsonPropertyName("finalNetSalary")]
    public required decimal FinalNetSalary { get; init; }

    [JsonPropertyName("employerTotalCost")]
    public required decimal EmployerTotalCost { get; init; }

    [JsonPropertyName("totalSgkExemption")]
    public required decimal TotalSgkExemption { get; init; }
}
