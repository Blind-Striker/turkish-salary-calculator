using System.Text.Json;
using System.Text.Json.Nodes;
using Testably.Abstractions;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// The recorded Angular outputs: a line with the field names, then one line for each scenario.
/// The inputs are frozen alongside the amounts and do not change when the library adds another year.
/// </summary>
internal static class AngularRecording
{
    private const string FileName = "angular-outputs.jsonl";

    private static readonly RealFileSystem FileSystem = new();

    public static IEnumerable<Func<RecordedScenario>> Scenarios()
    {
        var lines = FileSystem.File.ReadLines(FileSystem.Path.Combine(AppContext.BaseDirectory, "Parity", FileName));
        string[]? fields = null;

        foreach (var line in lines)
        {
            if (fields is null)
            {
                fields = JsonSerializer.Deserialize(line, ParityJsonContext.Default.StringArray)!;
                continue;
            }

            var scenario = Read(fields, JsonSerializer.Deserialize(line, ParityJsonContext.Default.RecordedLine)!);
            yield return () => scenario;
        }
    }

    private static RecordedScenario Read(string[] fields, RecordedLine line)
    {
        var months = line.Months.Select(amounts => ReadMonth(fields, amounts)).ToList();

        return new RecordedScenario(
            line.Id,
            line.Description,
            line.Input,
            new TestOutput
            {
                Months = months,
                Totals = new TotalsOutput
                {
                    CalculatedGrossSalary = months.Sum(month => month.CalculatedGrossSalary),
                    NetSalary = months.Sum(month => month.NetSalary),
                    FinalNetSalary = months.Sum(month => month.FinalNetSalary),
                    EmployerTotalCost = months.Sum(month => month.EmployerTotalCost),
                    TotalSgkExemption = months.Sum(month => month.TotalSgkExemption),
                },
            });
    }

    private static MonthOutput ReadMonth(string[] fields, decimal[] amounts)
    {
        var month = new JsonObject(fields.Zip(amounts, (field, amount) => KeyValuePair.Create(field, (JsonNode?)amount)));

        return month.Deserialize(ParityJsonContext.Default.MonthOutput)!;
    }
}
