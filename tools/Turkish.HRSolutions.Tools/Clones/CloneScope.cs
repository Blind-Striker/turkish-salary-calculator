namespace Turkish.HRSolutions.Tools.Clones;

/// <summary>
/// A folder that is searched for copied code. Its baseline holds the copies that are accepted.
/// </summary>
internal sealed record CloneScope(string Folder)
{
    public static IReadOnlyList<CloneScope> All { get; } = [new("src"), new("tests"), new("tools"), new("playground"), new("sandbox")];

    public string Baseline => $"{CloneDetector.Folder}/{Folder}.baseline.json";
}
