using Microsoft.CodeAnalysis.Text;
using Testably.Abstractions;
using Turkish.HRSolutions.Tools.Tests.RepositoryGates.Support;
using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates;

/// <summary>
/// The namespace rule of the library (<see cref="NamespacePolicy"/>) against its real source, which it must accept, and against
/// small files that each keep or break one part of the rule.
/// </summary>
[ClassDataSource<TestSourceCorpusSession>(Shared = SharedType.PerTestSession)]
public sealed class NamespacePolicyTests(TestSourceCorpusSession session)
{
    private const string Folder = NamespacePolicy.SourceFolder + "Application/Requests/";
    private const string FolderNamespace = NamespacePolicy.PublicNamespace + ".Application.Requests";

    private static readonly RealFileSystem FileSystem = new();

    [Test]
    public async Task Library_Should_Declare_The_Namespace_That_Its_Types_Require()
    {
        var files = new List<CSharpSourceFile>();
        foreach (var path in session.Corpus.Paths.Where(static path => path.StartsWith(NamespacePolicy.SourceFolder, StringComparison.Ordinal) && path.EndsWith(".cs", StringComparison.Ordinal)))
        {
            files.Add(SourceFile(path, await FileSystem.File.ReadAllTextAsync(FileSystem.Path.Combine(session.Root, path))));
        }

        await Assert.That(files).IsNotEmpty();
        await Assert.That(files.SelectMany(NamespacePolicy.Violations)).IsEmpty();
    }

    [Test]
    [Arguments(NamespacePolicy.PublicNamespace, "public sealed class Widget;")]
    [Arguments(NamespacePolicy.PublicNamespace, "public\nsealed class Widget;")]
    [Arguments(FolderNamespace, "internal sealed class Widget;")]
    public async Task Violations_Should_Admit_A_Type_In_Its_Namespace(string declaredNamespace, string type)
    {
        await Assert.That(NamespacePolicy.Violations(SourceFile($"{Folder}Widget.cs", $"namespace {declaredNamespace};\n{type}"))).IsEmpty();
    }

    [Test]
    [Arguments($"namespace {FolderNamespace};\npublic sealed class Widget;")]
    [Arguments($"namespace {FolderNamespace};\npublic\nsealed class Widget;")]
    [Arguments($"namespace {FolderNamespace};\npublic delegate void Widget();")]
    [Arguments($"namespace {NamespacePolicy.PublicNamespace};\ninternal sealed class Widget;")]
    [Arguments($"namespace {NamespacePolicy.PublicNamespace};\npublic sealed class Widget;\ninternal sealed class WidgetCompanion;")]
    [Arguments("public sealed class Widget;")]
    [Arguments($"namespace {NamespacePolicy.PublicNamespace};")]
    public async Task Violations_Should_Refuse_A_File_That_Departs_From_The_Rule(string text)
    {
        await Assert.That(NamespacePolicy.Violations(SourceFile($"{Folder}Widget.cs", text)).Count).IsEqualTo(1);
    }

    private static CSharpSourceFile SourceFile(string path, string content)
    {
        var text = SourceText.From(content);

        return new CSharpSourceFile(path, text, CSharpSourceReader.Read(text));
    }
}
