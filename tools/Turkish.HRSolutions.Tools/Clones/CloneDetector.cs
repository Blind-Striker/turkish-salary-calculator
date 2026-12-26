using System.Globalization;
using System.IO.Abstractions;
using System.Text.Json;
using CliWrap;
using CliWrap.Buffered;

namespace Turkish.HRSolutions.Tools.Clones;

/// <summary>
/// Runs the pinned jscpd through Bun and reads its report.
/// </summary>
internal sealed class CloneDetector(IFileSystem fileSystem)
{
    public const string Folder = "tools/jscpd";

    private const string Runner = Folder + "/node_modules/jscpd/run-jscpd.js";

    public void EnsureInstalled(string root)
    {
        if (!fileSystem.File.Exists(fileSystem.Path.Combine(root, Runner)))
        {
            throw new ToolRefusalException(
                $"The clone detector is not installed. Run once: cd {Folder} && bun install --frozen-lockfile --ignore-scripts");
        }
    }

    public async Task<CloneReport> RunAsync(string root, CloneScope scope, bool updateBaseline, CancellationToken cancellationToken)
    {
        using var work = new TemporaryFolder(fileSystem.Directory.CreateTempSubdirectory("salary-tool-clones-"));

        var result = await Cli.Wrap("bun")
            .WithArguments([Runner, scope.Folder, "--config", Folder + "/config.json", "--output", work.Path, "--baseline", scope.Baseline,
                "--fail-on-empty", updateBaseline ? "--update-baseline" : "--fail-on-new-clones"])
            .WithWorkingDirectory(root)
            .WithValidation(CommandResultValidation.None)
            .ExecuteBufferedAsync(cancellationToken)
            .ConfigureAwait(false);

        var path = fileSystem.Path.Combine(work.Path, "jscpd-report.json");
        if (!fileSystem.File.Exists(path))
        {
            throw new ToolRefusalException($"jscpd wrote no report for '{scope.Folder}': {result.StandardError.Trim()}");
        }

        using var report = JsonDocument.Parse(await fileSystem.File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false));
        var total = report.RootElement.GetProperty("statistics").GetProperty("total");

        return new CloneReport(
            scope,
            result.IsSuccess,
            total.GetProperty("clones").GetInt32(),
            total.GetProperty("percentage").GetDecimal(),
            [.. NewClones(scope, report.RootElement)],
            result.StandardError.Trim());
    }

    private static IEnumerable<string> NewClones(CloneScope scope, JsonElement report) =>
        report.GetProperty("duplicates").EnumerateArray()
            .Where(clone => clone.TryGetProperty("isNew", out var isNew) && isNew.GetBoolean())
            .Select(clone => $"{Location(scope, clone.GetProperty("firstFile"))} <-> {Location(scope, clone.GetProperty("secondFile"))}");

    private static string Location(CloneScope scope, JsonElement file) => string.Create(
        CultureInfo.InvariantCulture,
        $"{scope.Folder}/{file.GetProperty("name").GetString()}:{file.GetProperty("start").GetInt32()}-{file.GetProperty("end").GetInt32()}");

    private sealed class TemporaryFolder(IDirectoryInfo folder) : IDisposable
    {
        public string Path => folder.FullName;

        public void Dispose() => folder.Delete(recursive: true);
    }
}
