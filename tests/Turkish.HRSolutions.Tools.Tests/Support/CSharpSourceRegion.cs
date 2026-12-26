using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Turkish.HRSolutions.Tools.Tests.Support;

internal sealed record CSharpSourceRegion(CompilationUnitSyntax Root, int LineOffset);
