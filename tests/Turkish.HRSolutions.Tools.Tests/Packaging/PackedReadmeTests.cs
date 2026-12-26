using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Testably.Abstractions;
using TUnit.Assertions.Enums;

namespace Turkish.HRSolutions.Tools.Tests.Packaging;

/// <summary>
/// The README the package carries links the repository at the commit the package was built from,
/// the commit its own nuspec records, so the files it points to match the package. The
/// repository's README links master; only the packed copy is rewritten. The CI status badge keeps
/// pointing at master, because it reports master's state rather than linking a file.
/// </summary>
[ClassDataSource<PackedConsumerFeed>(Shared = SharedType.PerTestSession)]
public sealed partial class PackedReadmeTests(PackedConsumerFeed feed)
{
    private static readonly RealFileSystem FileSystem = new();

    [Test]
    public async Task Readme_Should_Link_The_Commit_It_Was_Built_From()
    {
        await using var stream = FileSystem.File.OpenRead(feed.PackagePath);
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var readme = await ReadEntryAsync(archive, "README.md");
        var nuspec = XDocument.Parse(await ReadEntryAsync(archive, PackedConsumerFeed.PackageId + ".nuspec"));
        var repository = nuspec.Descendants().Single(static element => element.Name.LocalName == "repository");
        var url = repository.Attribute("url")?.Value ?? string.Empty;
        var commit = repository.Attribute("commit")?.Value ?? string.Empty;
        var link = new Regex(Regex.Escape(url) + @"/(?:blob|tree)/(?<ref>[^/)\s]+)/", RegexOptions.None, Regex.InfiniteMatchTimeout);
        var references = link.Matches(readme).Select(static match => match.Groups["ref"].Value).Distinct(StringComparer.Ordinal);

        await Assert.That(commit).Matches(CommitPattern());
        await Assert.That(readme).DoesNotContain(url + "/blob/master/");
        await Assert.That(readme).DoesNotContain(url + "/tree/master/");
        await Assert.That(references).IsEquivalentTo([commit], CollectionOrdering.Matching);
    }

    private static async Task<string> ReadEntryAsync(ZipArchive archive, string name)
    {
        var entry = archive.GetEntry(name) ?? throw new InvalidOperationException("The package carries no " + name + ".");
        using var reader = new StreamReader(await entry.OpenAsync());
        return await reader.ReadToEndAsync();
    }

    [GeneratedRegex("^[0-9a-f]{40}$", RegexOptions.None, Timeout.Infinite)]
    private static partial Regex CommitPattern();
}
