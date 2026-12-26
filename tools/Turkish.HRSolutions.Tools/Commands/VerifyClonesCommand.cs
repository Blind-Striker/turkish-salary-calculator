using System.ComponentModel;
using System.Globalization;
using System.IO.Abstractions;
using Spectre.Console;
using Spectre.Console.Cli;
using Turkish.HRSolutions.Tools.Clones;

namespace Turkish.HRSolutions.Tools.Commands;

/// <summary>
/// Searches every scope for copied code and fails when one holds a copy that its baseline does not.
/// </summary>
internal sealed class VerifyClonesCommand(IFileSystem fileSystem, IAnsiConsole console, CloneDetector detector)
    : AsyncCommand<VerifyClonesCommand.Settings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, Settings settings, CancellationToken cancellationToken)
    {
        var root = fileSystem.Directory.GetCurrentDirectory();
        detector.EnsureInstalled(root);

        var passed = true;
        foreach (var scope in CloneScope.All)
        {
            var report = await detector.RunAsync(root, scope, settings.UpdateBaseline, cancellationToken).ConfigureAwait(false);
            passed &= report.Passed && report.StaleEntries.Count == 0;

            console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"{scope.Folder}: {report.Clones} clones, {report.Percentage:0.00}% of the lines, {report.NewClones.Count} new");
            foreach (var clone in settings.UpdateBaseline ? [] : report.NewClones)
            {
                console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"  [red]new:[/] {clone}");
            }

            if (report.StaleEntries.Count > 0)
            {
                console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"  [red]gone:[/] {report.StaleEntries.Count} accepted copies left; run verify-clones --update-baseline");
            }

            if (!report.Passed && report.NewClones.Count == 0)
            {
                console.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"  [red]jscpd failed:[/] {report.Diagnostics}");
            }
        }

        return passed ? 0 : 1;
    }

    internal sealed class Settings : CommandSettings
    {
        [CommandOption("--update-baseline")]
        [Description("Accept the copies that exist now.")]
        public bool UpdateBaseline { get; init; }
    }
}
