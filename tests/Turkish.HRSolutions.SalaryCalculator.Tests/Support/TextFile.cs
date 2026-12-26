using Testably.Abstractions;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Support;

/// <summary>
/// Reads and writes text files on every target framework.
/// </summary>
internal static class TextFile
{
    private static readonly RealFileSystem FileSystem = new();

#if NET
    public static Task<string[]> ReadLinesAsync(string path) => FileSystem.File.ReadAllLinesAsync(path);

    public static Task WriteAsync(string path, string text) => FileSystem.File.WriteAllTextAsync(path, text);
#else // IFile.ReadAllLinesAsync and WriteAllTextAsync are missing, because System.IO.File does not have them here.
    public static Task<string[]> ReadLinesAsync(string path) => Task.FromResult(FileSystem.File.ReadAllLines(path));

    public static Task WriteAsync(string path, string text)
    {
        FileSystem.File.WriteAllText(path, text);

        return Task.CompletedTask;
    }
#endif
}
