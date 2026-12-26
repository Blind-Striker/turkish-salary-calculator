using Turkish.HRSolutions.Tools.Benchmarks;

namespace Turkish.HRSolutions.Tools.Tests;

public sealed class AllocationBaselineTests
{
    private static readonly BenchmarkCase Year = new(".NET 11.0", "Year", Bytes: 5_760, Nanoseconds: 1);
    private static readonly BenchmarkCase File = new(".NET 11.0", "File", Bytes: 214_000, Nanoseconds: 1);

    private static readonly string Baseline = AllocationBaseline.Format([Year, File]);

    [Test]
    [Arguments(5_760, 214_000)]
    [Arguments(5_762, 214_100)]
    public async Task Compare_Should_FindNothing_When_OnlyNoiseDiffers(long year, long file)
    {
        await Assert.That(AllocationBaseline.Compare(Baseline, [Year with { Bytes = year }, File with { Bytes = file }])).IsEmpty();
    }

    /// <summary>One small object more, one small object less, and a tenth more in the large case.</summary>
    [Test]
    [Arguments(5_784, 214_000, "Year")]
    [Arguments(5_736, 214_000, "Year")]
    [Arguments(5_760, 235_400, "File")]
    public async Task Compare_Should_NameTheCase_When_ItsBytesChanged(long year, long file, string expected)
    {
        var differences = AllocationBaseline.Compare(Baseline, [Year with { Bytes = year }, File with { Bytes = file }]);

        await Assert.That(differences.Single()).StartsWith(expected);
    }

    [Test]
    public async Task Compare_Should_NameACase_That_OnlyOneSideKnows()
    {
        var differences = AllocationBaseline.Compare(Baseline, [Year, File with { Name = "Renamed" }]);

        await Assert.That(differences.Any(static difference => difference.Contains("nothing recorded", StringComparison.Ordinal))).IsTrue();
        await Assert.That(differences.Any(static difference => difference.Contains("not measured", StringComparison.Ordinal))).IsTrue();
    }
}
