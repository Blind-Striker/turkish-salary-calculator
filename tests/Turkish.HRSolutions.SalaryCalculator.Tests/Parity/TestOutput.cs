using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

public sealed record TestOutput
{
    [JsonPropertyName("months")]
    public required IReadOnlyList<MonthOutput> Months { get; init; }

    [JsonPropertyName("totals")]
    public required TotalsOutput Totals { get; init; }
}
