using System.ComponentModel;
using System.Globalization;
using System.IO.Abstractions;
using Spectre.Console;
using Spectre.Console.Cli;
using Turkish.HRSolutions.Tools.Benchmarks;

namespace Turkish.HRSolutions.Tools.Commands;

/// <summary>
/// Compares the bytes of a benchmark run with the recorded ones.
/// </summary>
internal sealed class CheckAllocationsCommand(IFileSystem fileSystem, IAnsiConsole console, BenchmarkRun run)
    : AsyncCommand<CheckAllocationsCommand.Settings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var measured = await run.ReadAsync(settings.Run, cancellationToken).ConfigureAwait(false);
        var baseline = await fileSystem.File.ReadAllTextAsync(AllocationBaseline.FilePath, cancellationToken).ConfigureAwait(false);
        if (settings.UpdateBaseline)
        {
            await fileSystem.File.WriteAllTextAsync(AllocationBaseline.FilePath, AllocationBaseline.Update(baseline, measured), cancellationToken).ConfigureAwait(false);
            console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"{measured.Count} benchmarks recorded in {AllocationBaseline.FilePath}");
            return 0;
        }

        var differences = AllocationBaseline.Compare(baseline, measured);
        foreach (var difference in differences)
        {
            console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"[red]{difference}[/]");
        }

        console.MarkupLineInterpolated(
            CultureInfo.InvariantCulture,
            $"{measured.Count} benchmarks, {differences.Count} differences{(differences.Count == 0 ? "" : ". When they are right, run check-allocations --update-baseline and give the reason in the pull request")}");

        return differences.Count == 0 ? 0 : 1;
    }

    internal sealed class Settings : CommandSettings
    {
        [CommandArgument(0, "<RUN>")]
        [Description("The folder that --artifacts named.")]
        public string Run { get; init; } = "";

        [CommandOption("--update-baseline")]
        [Description("Record the bytes of this run.")]
        public bool UpdateBaseline { get; init; }
    }
}
