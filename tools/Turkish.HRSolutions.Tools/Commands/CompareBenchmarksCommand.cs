using System.ComponentModel;
using System.Globalization;
using Spectre.Console;
using Spectre.Console.Cli;
using Turkish.HRSolutions.Tools.Benchmarks;
using Turkish.HRSolutions.Tools.Infrastructure;

namespace Turkish.HRSolutions.Tools.Commands;

/// <summary>
/// Prints two benchmark runs side by side as a Markdown table, for a pull request.
/// </summary>
internal sealed class CompareBenchmarksCommand(IAnsiConsole console, BenchmarkRun run) : AsyncCommand<CompareBenchmarksCommand.Settings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var before = (await run.ReadAsync(settings.Before, cancellationToken).ConfigureAwait(false)).ToDictionary(static each => (each.Runtime, each.Name));
        var after = (await run.ReadAsync(settings.After, cancellationToken).ConfigureAwait(false)).ToDictionary(static each => (each.Runtime, each.Name));

        if (!before.Keys.Intersect(after.Keys).Any())
        {
            throw new BenchmarkRunException(
                $"The runs share no benchmark case. Runtimes before: {Runtimes(before.Values)}. Runtimes after: {Runtimes(after.Values)}. "
                + "Cases join on runtime and name: measure the same benchmarks with the same --runtimes in both runs.");
        }

        WriteRunIdentity("before", before.Values);
        WriteRunIdentity("after", after.Values);
        WriteRuntimeLegMismatchWarning(Runtimes(before.Values), Runtimes(after.Values));

        // Not through Spectre: the table must arrive unchanged when it is copied or redirected.
        var output = Console.Out;
        await output.WriteLineAsync("\n| Runtime | Benchmark | Time | | Memory | |\n|---|---|---:|---:|---:|---:|".AsMemory(), cancellationToken).ConfigureAwait(false);
        foreach (var key in before.Keys.Union(after.Keys).OrderBy(static key => key.Runtime, StringComparer.Ordinal).ThenBy(static key => key.Name, StringComparer.Ordinal))
        {
            var row = (before.GetValueOrDefault(key), after.GetValueOrDefault(key)) switch
            {
                ({ } old, { } now) => $"{Time(old)} → {Time(now)} | {Change(old.Nanoseconds, now.Nanoseconds)} | {Bytes(old)} → {Bytes(now)} | {Change(old.Bytes, now.Bytes)}",
                (null, { } now) => $"{Time(now)} | new | {Bytes(now)} | new",
                ({ } old, _) => $"{Time(old)} | gone | {Bytes(old)} | gone",
                _ => "",
            };
            await output.WriteLineAsync($"| {key.Runtime} | {key.Name} | {row} |".AsMemory(), cancellationToken).ConfigureAwait(false);
        }

        return 0;
    }

    private void WriteRunIdentity(string side, IReadOnlyCollection<BenchmarkCase> cases)
    {
        console.MarkupLineUnwrapped($"[grey]{side} BenchmarkDotNet:[/] {Markup.Escape(DistinctValues(cases, static each => each.BenchmarkDotNetVersion, " | "))}");
        console.MarkupLineUnwrapped($"[grey]{side} host:[/] {Markup.Escape(DistinctValues(cases, static each => each.Host, " | "))}");
    }

    /// <summary>A partial form of the refusal above: when the runs' runtime label sets
    /// differ, every case on a leg only one side has is silently one-sided, so say so once.</summary>
    private void WriteRuntimeLegMismatchWarning(string before, string after)
    {
        if (!string.Equals(before, after, StringComparison.Ordinal))
        {
            console.MarkupLineUnwrapped(
                $"[yellow]warning:[/] the runs carry different runtime legs (before: {Markup.Escape(before)}; "
                + $"after: {Markup.Escape(after)}); every case on a leg only one side has is one-sided.");
        }
    }

    private static string Runtimes(IReadOnlyCollection<BenchmarkCase> cases) => DistinctValues(cases, static each => $"'{each.Runtime}'", ", ");

    private static string DistinctValues(IReadOnlyCollection<BenchmarkCase> cases, Func<BenchmarkCase, string> value, string separator) =>
        string.Join(separator, cases.Select(value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal));

    private static string Time(BenchmarkCase each) => string.Create(CultureInfo.InvariantCulture, $"{each.Nanoseconds / 1_000:N1} µs");

    private static string Bytes(BenchmarkCase each) => string.Create(CultureInfo.InvariantCulture, $"{each.Bytes:N0} B");

    private static string Change(double before, double after)
        => before <= 0 ? "" : string.Create(CultureInfo.InvariantCulture, $"{(after - before) / before * 100:+0;-0;0} %");

    internal sealed class Settings : GlobalSettings
    {
        [CommandArgument(0, "<BEFORE>")]
        [Description("The folder of the run before the change.")]
        public string Before { get; init; } = "";

        [CommandArgument(1, "<AFTER>")]
        [Description("The folder of the run after the change.")]
        public string After { get; init; } = "";
    }
}
