using System.IO.Compression;
using Testably.Abstractions;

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

    [Test]
    public async Task Package_Should_Hold_Its_License_Notices_And_Readme()
    {
        await using var stream = FileSystem.File.OpenRead(feed.PackagePath);
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var files = archive.Entries.Select(static entry => entry.FullName).ToArray();

        await Assert.That(files).Contains("LICENSE");
        await Assert.That(files).Contains("THIRD-PARTY-NOTICES.md");
        await Assert.That(files).Contains("README.md");
    }
}
