using System.IO.Abstractions;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// One scenario with the output that the Angular calculator gave for it.
/// </summary>
public sealed record RecordedScenario(string TestId, string Description, TestInput Input, TestOutput Output)
{
    /// <inheritdoc />
    public override string ToString() => TestId;
}

/// <summary>
/// The recorded Angular outputs: a line with the field names, then one line for each scenario.
/// Inputs are recorded too, because the scenario list depends on the newest year in the library.
/// </summary>
internal static class AngularRecording
{
    private const string FileName = "angular-outputs.jsonl";

    /// <summary>Six decimals keep the file small and stay far below the compared precision.</summary>
    private const int Decimals = 6;

    private static readonly FileSystem FileSystem = new();

    public static IEnumerable<Func<RecordedScenario>> Scenarios()
    {
        var lines = FileSystem.File.ReadLines(FileSystem.Path.Combine(AppContext.BaseDirectory, "Parity", FileName));
        string[]? fields = null;

        foreach (var line in lines)
        {
            if (fields is null)
            {
                fields = JsonSerializer.Deserialize<string[]>(line)!;
                continue;
            }

            var scenario = Read(fields, JsonNode.Parse(line)!);
            yield return () => scenario;
        }
    }

    public static async Task WriteAsync(IReadOnlyList<RecordedScenario> scenarios)
    {
        var fields = ToObject(scenarios[0].Output.Months[0]).Select(field => field.Key).ToArray();
        var lines = new List<string> { JsonSerializer.Serialize(fields) };
        lines.AddRange(scenarios.Select(ToLine));

        var root = AngularCalculatorClient.ResolveRepoRoot(FileSystem);
        var path = FileSystem.Path.Combine(root, "tests", "Turkish.HRSolutions.SalaryCalculator.Tests", "Parity", FileName);
        await FileSystem.File.WriteAllTextAsync(path, string.Join('\n', lines) + '\n').ConfigureAwait(false);
    }

    private static string ToLine(RecordedScenario scenario)
    {
        var months = scenario.Output.Months.Select(month => ToObject(month).Select(field => Round(field.Value!)).ToArray());

        return JsonSerializer.Serialize(new { id = scenario.TestId, description = scenario.Description, input = scenario.Input, months });
    }

    private static RecordedScenario Read(string[] fields, JsonNode line)
    {
        var months = line["months"]!.AsArray().Select(month => ReadMonth(fields, month!.AsArray())).ToList();

        return new RecordedScenario(
            line["id"]!.GetValue<string>(),
            line["description"]!.GetValue<string>(),
            line["input"].Deserialize<TestInput>()!,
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

    private static MonthOutput ReadMonth(string[] fields, JsonArray values)
    {
        var month = new JsonObject(fields.Zip(values, (field, value) => KeyValuePair.Create(field, value?.DeepClone())));

        return month.Deserialize<MonthOutput>()!;
    }

    private static JsonObject ToObject(MonthOutput month) => JsonSerializer.SerializeToNode(month)!.AsObject();

    private static decimal Round(JsonNode value) => decimal.Round(value.GetValue<decimal>(), Decimals) / 1.0000000000000000000000000000m;
}
