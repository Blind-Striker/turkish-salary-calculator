using System.Globalization;

namespace Turkish.HRSolutions.Tools.Benchmarks;

/// <summary>
/// The recorded bytes of every benchmark: one line for each, with the runtime, the name and the bytes between tabs.
/// </summary>
public static class AllocationBaseline
{
    /// <summary>Where the baseline is, from the root of the repository.</summary>
    public const string FilePath = "tests/Turkish.HRSolutions.SalaryCalculator.Performance.Tests/allocation-baseline.tsv";

    /// <summary>Writes the cases as lines.</summary>
    public static string Format(IEnumerable<BenchmarkCase> cases) => string.Concat(cases
        .OrderBy(static each => each.Runtime, StringComparer.Ordinal)
        .ThenBy(static each => each.Name, StringComparer.Ordinal)
        .Select(static each => string.Create(CultureInfo.InvariantCulture, $"{each.Runtime}\t{each.Name}\t{each.Bytes}\n")));

    /// <summary>
    /// Every difference between a run and the baseline. Fewer bytes are a difference too, so that a gain is recorded and stays.
    /// </summary>
    public static IReadOnlyList<string> Compare(string baseline, IReadOnlyList<BenchmarkCase> measured)
    {
        ArgumentNullException.ThrowIfNull(baseline);
        ArgumentNullException.ThrowIfNull(measured);

        var recorded = baseline
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(static line => line.TrimEnd('\r').Split('\t'))
            .ToDictionary(static columns => (Runtime: columns[0], Name: columns[1]), static columns => long.Parse(columns[2], CultureInfo.InvariantCulture));

        return
        [
            .. measured
                .Where(each => !recorded.TryGetValue((each.Runtime, each.Name), out var bytes) || !IsSame(bytes, each.Bytes))
                .Select(each => recorded.TryGetValue((each.Runtime, each.Name), out var bytes)
                    ? string.Create(CultureInfo.InvariantCulture, $"{each.Name} on {each.Runtime}: {bytes} bytes recorded, {each.Bytes} measured")
                    : string.Create(CultureInfo.InvariantCulture, $"{each.Name} on {each.Runtime}: {each.Bytes} bytes measured, nothing recorded")),
            .. recorded.Keys
                .Except(measured.Select(static each => (each.Runtime, each.Name)))
                .Select(static missing => $"{missing.Name} on {missing.Runtime}: recorded, but not measured"),
        ];
    }

    /// <summary>
    /// BenchmarkDotNet divides by the number of calls, so a byte or two is noise. The smallest object has 24 bytes. A large case
    /// may move by a thousandth, because the runtime grows its own buffers now and then.
    /// </summary>
    private static bool IsSame(long recorded, long measured) => Math.Abs(measured - recorded) < Math.Max(24, recorded / 1_000);
}
