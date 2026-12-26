namespace Turkish.HRSolutions.Tools.Clones;

/// <summary>
/// The result of one scope: its totals, the copies that the baseline does not hold, and whether the detector accepts it.
/// </summary>
internal sealed record CloneReport(CloneScope Scope, bool Passed, int Clones, decimal Percentage, IReadOnlyList<string> NewClones, string Diagnostics);
