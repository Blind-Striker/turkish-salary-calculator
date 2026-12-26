using Microsoft.CodeAnalysis.Text;

namespace Turkish.HRSolutions.Tools.Tests.Support;

internal sealed record CSharpSourceFile(string Path, SourceText Text, IReadOnlyList<CSharpSourceRegion> Regions);
