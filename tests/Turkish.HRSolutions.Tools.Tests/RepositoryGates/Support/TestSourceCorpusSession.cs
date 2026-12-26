using System.IO.Abstractions;
using Testably.Abstractions;
using TUnit.Core.Interfaces;
using Turkish.HRSolutions.Tools.Infrastructure;
using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates.Support;

/// <summary>Completed test syntax shared by all repository source guards in one test session.</summary>
public sealed class TestSourceCorpusSession : IAsyncInitializer
{
    private readonly IFileSystem _fileSystem;
    private readonly IProcessRunner _runner;
    private string? _root;
    private TestSourceCorpus? _corpus;

    /// <summary>Creates the real-repository fixture used by TUnit.</summary>
    public TestSourceCorpusSession()
        : this(new RealFileSystem(), new CliWrapProcessRunner(), null)
    {
    }

    internal TestSourceCorpusSession(IFileSystem fileSystem, IProcessRunner runner, string? root)
    {
        _fileSystem = fileSystem;
        _runner = runner;
        _root = root;
    }

    internal TestSourceCorpus Corpus => _corpus ?? throw new InvalidOperationException("The corpus is not initialized.");

    internal string Root => _root ?? throw new InvalidOperationException("The corpus is not initialized.");

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        var root = _root ??= new RepositoryRoot(_fileSystem).Locate();
        // TUnit initialization has no cancellation token; the fixture outlives any one test.
        var paths = await new RepositoryFileSet(_fileSystem).EnumerateAsync(root, _runner, CancellationToken.None);
        var corpus = await new TestSourceCorpusReader(_fileSystem).ReadAsync(root, paths, CancellationToken.None);
        // Every guard passes over nothing.
        _corpus = corpus.Files.Count > 0 ? corpus : throw new InvalidOperationException($"Git lists no C# test file below '{root}'.");
    }

    internal async Task<IReadOnlyList<string>> CheckAsync(string name, IReadOnlyList<RepositoryGateSite> sites, string rule, CancellationToken cancellationToken)
    {
        var path = "tests/Turkish.HRSolutions.Tools.Tests/RepositoryGates/" + name + ".txt";
        var text = await _fileSystem.File.ReadAllTextAsync(_fileSystem.Path.Combine(Root, path), cancellationToken);
        return SiteList.Compare(path, SiteList.Parse(path, text), sites, rule);
    }
}
