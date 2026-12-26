using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates;

/// <summary>
/// The namespace rule of the library, which replaces IDE0130 there: a public type declares the namespace of the library,
/// wherever its file stands, and every other type declares the namespace of its folder. So one <c>using</c> finds the whole
/// public API, and moving a file never changes it. A file that the rule cannot classify is refused.
/// </summary>
internal static class NamespacePolicy
{
    public const string SourceFolder = "src/" + PublicNamespace + "/";
    public const string PublicNamespace = "Turkish.HRSolutions.SalaryCalculator";

    public static IReadOnlyList<string> Violations(CSharpSourceFile file)
    {
        var root = file.Regions[0].Root;
        var declaration = root.Members.OfType<BaseNamespaceDeclarationSyntax>().FirstOrDefault();
        var types = (declaration?.Members ?? root.Members).Where(static member => member is BaseTypeDeclarationSyntax or DelegateDeclarationSyntax).ToArray();
        if (declaration is null || types.Length is 0)
        {
            return [$"{file.Path}: declares no namespace or no top-level type"];
        }

        var declared = declaration.Name.ToString();
        var folders = file.Path[SourceFolder.Length..].Split('/')[..^1];
        var folderNamespace = string.Join('.', [PublicNamespace, .. folders]);

        return [.. from type in types
                   let isPublic = type.Modifiers.Any(SyntaxKind.PublicKeyword)
                   let expected = isPublic ? PublicNamespace : folderNamespace
                   where !string.Equals(declared, expected, StringComparison.Ordinal)
                   select $"{file.Path}: {(isPublic ? "a public" : "an internal")} type declares '{declared}', not '{expected}'"];
    }
}
