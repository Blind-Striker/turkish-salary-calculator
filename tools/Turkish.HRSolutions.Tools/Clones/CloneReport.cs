namespace Turkish.HRSolutions.Tools.Clones;

/// <summary>
/// The result of one scope: its totals, the copies that the baseline does not hold, the accepted copies that are gone, and whether the detector accepts the scope.
/// </summary>
internal sealed record CloneReport(CloneScope Scope, bool Passed, int Clones, decimal Percentage, IReadOnlyList<string> NewClones, IReadOnlyList<string> StaleEntries, string Diagnostics);
