using Testably.Abstractions;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Providers;

/// <summary>
/// A file on the disk that is gone after the test.
/// </summary>
internal sealed class TemporaryFile : IDisposable
{
    private static readonly RealFileSystem FileSystem = new();

    private TemporaryFile(string path) => Path = path;

    public string Path { get; }

    public static async Task<TemporaryFile> CreateAsync(string content)
    {
        var path = FileSystem.Path.Combine(FileSystem.Path.GetTempPath(), FileSystem.Path.GetRandomFileName());
        await FileSystem.File.WriteAllTextAsync(path, content).ConfigureAwait(false);

        return new TemporaryFile(path);
    }

    public void Dispose() => FileSystem.File.Delete(Path);
}
