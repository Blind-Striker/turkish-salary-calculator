using System.ComponentModel;
using System.Globalization;
using Spectre.Console.Cli;
using Turkish.HRSolutions.Tools.Benchmarks;

namespace Turkish.HRSolutions.Tools.Commands;

/// <summary>
/// Prints two benchmark runs side by side as a Markdown table, for a pull request.
/// </summary>
internal sealed class CompareBenchmarksCommand(BenchmarkRun run) : AsyncCommand<CompareBenchmarksCommand.Settings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var before = (await run.ReadAsync(settings.Before, cancellationToken).ConfigureAwait(false)).ToDictionary(static each => (each.Runtime, each.Name));
        var after = (await run.ReadAsync(settings.After, cancellationToken).ConfigureAwait(false)).ToDictionary(static each => (each.Runtime, each.Name));

        // Not through Spectre: the table must arrive unchanged when it is copied or redirected.
        var output = Console.Out;
        await output.WriteLineAsync("| Runtime | Benchmark | Time | | Memory | |\n|---|---|---:|---:|---:|---:|".AsMemory(), cancellationToken).ConfigureAwait(false);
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

    private static string Time(BenchmarkCase each) => string.Create(CultureInfo.InvariantCulture, $"{each.Nanoseconds / 1_000:N1} µs");

    private static string Bytes(BenchmarkCase each) => string.Create(CultureInfo.InvariantCulture, $"{each.Bytes:N0} B");

    private static string Change(double before, double after)
        => before <= 0 ? "" : string.Create(CultureInfo.InvariantCulture, $"{(after - before) / before * 100:+0;-0;0} %");

    internal sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<BEFORE>")]
        [Description("The folder of the run before the change.")]
        public string Before { get; init; } = "";

        [CommandArgument(1, "<AFTER>")]
        [Description("The folder of the run after the change.")]
        public string After { get; init; } = "";
    }
}
