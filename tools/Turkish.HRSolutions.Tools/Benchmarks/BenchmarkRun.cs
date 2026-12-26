using System.IO.Abstractions;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Turkish.HRSolutions.Tools.Benchmarks;

/// <summary>
/// Reads what one BenchmarkDotNet run measured. A run with a failed case, without memory or without any case is refused, so
/// that a broken benchmark never looks like a good one.
/// </summary>
public sealed partial class BenchmarkRun(IFileSystem fileSystem)
{
    /// <summary>Reads the run in a folder that <c>--artifacts</c> named.</summary>
    /// <exception cref="BenchmarkRunException">The run has no complete measurement.</exception>
    public async Task<IReadOnlyList<BenchmarkCase>> ReadAsync(string folder, CancellationToken cancellationToken)
    {
        var results = fileSystem.Path.Combine(folder, "results");
        var files = fileSystem.Directory.Exists(results) ? fileSystem.Directory.GetFiles(results, "*-report-full.json") : [];
        var cases = new List<BenchmarkCase>();

        foreach (var file in files)
        {
            using var report = JsonDocument.Parse(await fileSystem.File.ReadAllTextAsync(file, cancellationToken).ConfigureAwait(false));
            cases.AddRange(report.RootElement.GetProperty("Benchmarks").EnumerateArray().Select(benchmark => WithHost(Read(benchmark), report.RootElement)));
        }

        if (cases.GroupBy(static each => (each.Runtime, each.Name)).FirstOrDefault(static group => group.Skip(1).Any()) is { Key: var twice })
        {
            throw new BenchmarkRunException($"'{results}' has '{twice.Name}' on {twice.Runtime} twice. Give every run a folder of its own.");
        }

        return cases.Count > 0 ? cases : throw new BenchmarkRunException($"'{results}' has no full JSON report of a benchmark run.");
    }

    private static BenchmarkCase WithHost(BenchmarkCase measured, JsonElement report) =>
        report.TryGetProperty("HostEnvironmentInfo", out var host) && host.ValueKind == JsonValueKind.Object
            ? measured with
            {
                BenchmarkDotNetVersion = Known(host, "BenchmarkDotNetVersion"),
                Host = $"{Known(host, "OsVersion")}; {Known(host, "ProcessorName")}; SDK {Known(host, "DotNetCliVersion")}",
            }
            : measured;

    private static string Known(JsonElement host, string property) =>
        host.TryGetProperty(property, out var value) && value.GetString() is { } text ? text : BenchmarkCase.Unknown;

    private static BenchmarkCase Read(JsonElement benchmark)
    {
        var parameters = Text(benchmark, "Parameters");
        var name = $"{Text(benchmark, "Type")}.{Text(benchmark, "Method")}" + (parameters.Length == 0 ? "" : $"({parameters})");

        return benchmark.TryGetProperty("Statistics", out var statistics) && statistics.ValueKind == JsonValueKind.Object
               && benchmark.TryGetProperty("Memory", out var memory) && memory.ValueKind == JsonValueKind.Object
               && memory.GetProperty("BytesAllocatedPerOperation") is { ValueKind: JsonValueKind.Number } bytes
            ? new BenchmarkCase(RuntimeOf(Text(benchmark, "DisplayInfo")), name, bytes.GetInt64(), statistics.GetProperty("Median").GetDouble())
            : throw new BenchmarkRunException($"'{name}' failed or was measured without memory.");
    }

    private static string Text(JsonElement benchmark, string property) => benchmark.GetProperty(property).GetString() ?? "";

    private static string RuntimeOf(string displayInfo) => RuntimePattern().Match(displayInfo) is { Success: true } match
        ? match.Groups["runtime"].Value
        : throw new BenchmarkRunException($"'{displayInfo}' names no runtime. Run the benchmarks with --runtimes.");

    // The caller names the report, so the text is not pinned and the match keeps a time limit.
    [GeneratedRegex(@"Runtime=(?<runtime>[^,)]+)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1_000)]
    private static partial Regex RuntimePattern();
}
