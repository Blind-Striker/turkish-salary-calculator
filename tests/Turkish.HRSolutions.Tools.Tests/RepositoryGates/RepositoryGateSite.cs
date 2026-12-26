using Microsoft.CodeAnalysis;
using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates;

internal sealed record RepositoryGateSite(string File, int Line, int Span, string Rule, string Detail)
{
    public static RepositoryGateSite At(CSharpSourceFile file, CSharpSourceRegion region, SyntaxNode node, string rule, string detail) =>
        new(file.Path, region.LineOffset + node.GetLocation().GetLineSpan().StartLinePosition.Line + 1, node.SpanStart, rule, detail);

    public override string ToString() => $"{File}:{Line}: {Rule}: {Detail}";
}
