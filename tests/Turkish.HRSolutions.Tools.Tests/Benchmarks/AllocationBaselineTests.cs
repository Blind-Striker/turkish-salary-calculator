using Turkish.HRSolutions.Tools.Benchmarks;

namespace Turkish.HRSolutions.Tools.Tests.Benchmarks;

public sealed class AllocationBaselineTests
{
    private static readonly BenchmarkCase Year = new(".NET 11.0", "Year", Bytes: 5_760, Nanoseconds: 1);
    private static readonly BenchmarkCase File = new(".NET 11.0", "File", Bytes: 214_000, Nanoseconds: 1);

    private static readonly string Baseline = AllocationBaseline.Format([Year, File]);

    [Test]
    [Arguments(5_760, 214_000)]
    [Arguments(5_762, 213_990)]
    public async Task Compare_Should_FindNothing_When_OnlyNoiseDiffers(long year, long file)
    {
        await Assert.That(AllocationBaseline.Compare(Baseline, [Year with { Bytes = year }, File with { Bytes = file }])).IsEmpty();
    }

    /// <summary>The examples of the gold standard for a run that measured 2,376 bytes.</summary>
    [Test]
    [Arguments(2_360, 0)]
    [Arguments(2_359, 1)]
    [Arguments(2_392, 0)]
    [Arguments(2_393, 1)]
    public async Task Compare_Should_Tolerate_SixteenBytes_InEitherDirection(long recorded, int differences)
    {
        var baseline = AllocationBaseline.Format([Year with { Bytes = recorded }]);

        await Assert.That(AllocationBaseline.Compare(baseline, [Year with { Bytes = 2_376 }])).Count().IsEqualTo(differences);
    }

    [Test]
    public async Task Update_Should_KeepTheLines_That_TheRunDidNotMeasure()
    {
        var otherRuntime = Year with { Runtime = ".NET 10.0" };
        var baseline = AllocationBaseline.Format([Year, File, otherRuntime]);

        var updated = AllocationBaseline.Update(baseline, [Year with { Bytes = 5_000 }]);

        await Assert.That(updated).IsEqualTo(AllocationBaseline.Format([Year with { Bytes = 5_000 }, File, otherRuntime]));
    }

    /// <summary>One small object more, one small object less, and one more in the large case.</summary>
    [Test]
    [Arguments(5_784, 214_000, "Year")]
    [Arguments(5_736, 214_000, "Year")]
    [Arguments(5_760, 214_024, "File")]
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
