using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates.Support;

internal sealed record TestSourceCorpus(IReadOnlyList<string> Paths, IReadOnlyList<CSharpSourceFile> Files);
