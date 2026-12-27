using System.IO.Compression;
using System.Xml.Linq;
using Testably.Abstractions;
using TUnit.Assertions.Enums;

namespace Turkish.HRSolutions.Tools.Tests.Packaging;

/// <summary>
/// The package holds everything a program needs from it. A project reference would hide a missing file or dependency.
/// </summary>
[ClassDataSource<PackedConsumerFeed>(Shared = SharedType.PerTestSession)]
public sealed class PackedConsumerTests(PackedConsumerFeed feed)
{
    private static readonly RealFileSystem FileSystem = new();

    [Test]
    [Timeout(300_000)]
    public async Task Package_Should_Work_In_A_Program_That_Knows_Only_The_Feed(CancellationToken cancellationToken)
    {
        const string program =
            """
            using System;
            using System.Globalization;
            using Turkish.HRSolutions.SalaryCalculator;

            var result = SalaryCalculatorBuilder.Create().UseGrossToNet().ForYear(2026).Calculate(60_000m);

            Console.WriteLine(result.Value[MonthsOfYear.January].NetSalary.ToString("N2", CultureInfo.InvariantCulture));
            """;

        var run = await feed.RunConsumerAsync(program, cancellationToken);

        await Assert.That(run.ExitCode).IsEqualTo(0).Because(run.Output);
        await Assert.That(run.Output.Trim()).IsEqualTo("47,356.62");
    }

    /// <summary>The program above runs on one target. A dependency that another target misses would fail only when a customer's program starts.</summary>
    [Test]
    public async Task Package_Should_Name_The_Dependencies_Of_Every_Target()
    {
        const string injection = "Microsoft.Extensions.DependencyInjection.Abstractions";
        const string json = "System.Text.Json";
        const string immutable = "System.Collections.Immutable";
        var nuspec = XDocument.Parse(await feed.ReadPackedAsync(PackedConsumerFeed.PackageId + ".nuspec"));

        var groups = nuspec.Descendants()
            .Where(static element => element.Name.LocalName == "group")
            .Select(static group => group.Attribute("targetFramework")?.Value + ": "
                + string.Join(' ', group.Elements().Select(static dependency => dependency.Attribute("id")?.Value).Order(StringComparer.Ordinal)));

        // NuGet decides the order of the groups.
        await Assert.That(groups).IsEquivalentTo(
        [
            ".NETFramework4.7.2: " + injection + " " + immutable + " " + json,
            ".NETStandard2.0: " + injection + " " + immutable + " " + json,
            "net10.0: " + injection,
            "net11.0: ",
        ], CollectionOrdering.Any);
    }

    [Test]
    public async Task Package_Should_Hold_Its_License_Notices_Readme_And_Icon()
    {
        await using var stream = FileSystem.File.OpenRead(feed.PackagePath);
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var files = archive.Entries.Select(static entry => entry.FullName).ToArray();

        await Assert.That(files).Contains("LICENSE");
        await Assert.That(files).Contains("THIRD-PARTY-NOTICES.md");
        await Assert.That(files).Contains("README.md");
        var metadata = XDocument.Parse(await feed.ReadPackedAsync(PackedConsumerFeed.PackageId + ".nuspec"));
        var icon = metadata.Descendants().Single(static element => element.Name.LocalName == "icon").Value;
        await Assert.That(files).Contains(icon);
    }
}
