using Testably.Abstractions.Testing;
using Turkish.HRSolutions.Tools.Benchmarks;

namespace Turkish.HRSolutions.Tools.Tests.Benchmarks;

public sealed class BenchmarkRunTests
{
    private const string Good = """
                                { "Benchmarks": [ {
                                  "DisplayInfo": "YearBenchmarks.Standard: Job-ABC(Runtime=.NET 11.0, IterationCount=3) [Mode=GrossToNet]",
                                  "Type": "YearBenchmarks", "Method": "Standard", "Parameters": "Mode=GrossToNet",
                                  "Statistics": { "Median": 28520.5 }, "Memory": { "BytesAllocatedPerOperation": 5760 }
                                } ] }
                                """;

    [Test]
    public async Task ReadAsync_Should_ReadNameRuntimeBytesAndTime()
    {
        var cases = await ReadAsync(Good);

        await Assert.That(cases.Single()).IsEqualTo(new BenchmarkCase(".NET 11.0", "YearBenchmarks.Standard(Mode=GrossToNet)", 5_760, 28_520.5));
    }

    /// <summary>A benchmark that threw, one without memory, one without a runtime, and a run without any.</summary>
    [Test]
    [Arguments("{ \"Median\": 28520.5 }", "null")]
    [Arguments("{ \"BytesAllocatedPerOperation\": 5760 }", "null")]
    [Arguments("Runtime=", "Clock=")]
    public async Task ReadAsync_Should_Refuse_When_ACaseIsIncomplete(string complete, string incomplete)
    {
        await Assert.That(() => ReadAsync(Good.Replace(complete, incomplete, StringComparison.Ordinal))).Throws<ToolRefusalException>();
    }

    [Test]
    public async Task ReadAsync_Should_Refuse_When_NothingWasMeasured()
    {
        await Assert.That(() => ReadAsync("""{ "Benchmarks": [] }""")).Throws<ToolRefusalException>();
        await Assert.That(() => new BenchmarkRun(new MockFileSystem()).ReadAsync("run", CancellationToken.None)).Throws<ToolRefusalException>();
    }

    [Test]
    public async Task ReadAsync_Should_Refuse_When_ACaseIsThereTwice()
    {
        var files = new MockFileSystem();
        files.Directory.CreateDirectory(files.Path.Combine("run", "results"));
        await files.File.WriteAllTextAsync(files.Path.Combine("run", "results", "One-report-full.json"), Good);
        await files.File.WriteAllTextAsync(files.Path.Combine("run", "results", "Two-report-full.json"), Good);

        await Assert.That(() => new BenchmarkRun(files).ReadAsync("run", CancellationToken.None)).Throws<ToolRefusalException>();
    }

    private static async Task<IReadOnlyList<BenchmarkCase>> ReadAsync(string report)
    {
        var files = new MockFileSystem();
        files.Directory.CreateDirectory(files.Path.Combine("run", "results"));
        await files.File.WriteAllTextAsync(files.Path.Combine("run", "results", "Year-report-full.json"), report);

        return await new BenchmarkRun(files).ReadAsync("run", CancellationToken.None);
    }
}
