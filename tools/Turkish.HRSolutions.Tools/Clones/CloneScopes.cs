namespace Turkish.HRSolutions.Tools.Clones;

/// <summary>
/// The clone gate's fixed scopes. The library, the tests, the tool, the playground and the sandbox are gated against
/// committed baselines, the tool also against a 3% ceiling and the tests against a 1.5% ceiling that
/// only falls.
/// </summary>
internal static class CloneScopes
{
    /// <summary>The folder of the pinned clone detector and its baselines, relative to the repository root.</summary>
    public const string DetectorFolder = "tools/jscpd";

    /// <summary>Gets every scope, in the order the gate runs them.</summary>
    public static IReadOnlyList<CloneScope> All { get; } =
    [
        new("src", "src", [], DetectorFolder + "/src.baseline.json", Threshold: null),
        new("tools", "tools", [DetectorFolder + "/**"], DetectorFolder + "/tools.baseline.json", Threshold: 3m),
        new("tests", "tests", [], DetectorFolder + "/tests.baseline.json", Threshold: 1.5m),
        new("playground", "playground", [], DetectorFolder + "/playground.baseline.json", Threshold: null),
        new("sandbox", "sandbox", [], DetectorFolder + "/sandbox.baseline.json", Threshold: null),
    ];
}
