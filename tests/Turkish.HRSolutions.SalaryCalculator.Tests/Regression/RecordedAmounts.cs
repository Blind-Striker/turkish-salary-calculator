using System.Globalization;
using Testably.Abstractions;
using Turkish.HRSolutions.SalaryCalculator.Tests.Support;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Regression;

/// <summary>
/// The file with one line for each <see cref="AmountGroup"/>.
/// </summary>
internal static class RecordedAmounts
{
    private const string FileName = "recorded-amounts.tsv";
    private const string Header = "year\ttype\tmode\tpayrolls\tfinalNet\ttotalCost\tdigest";

    private static readonly RealFileSystem FileSystem = new();

    public static async Task<IReadOnlyList<AmountGroup>> ReadAsync()
    {
        var lines = await TextFile.ReadLinesAsync(FileSystem.Path.Combine(AppContext.BaseDirectory, "Regression", FileName)).ConfigureAwait(false);

        return [.. lines.Skip(1).Select(static line => line.Split('\t')).Select(static row => new AmountGroup(string.Join('\t', row.Take(3)), int.Parse(row[3], CultureInfo.InvariantCulture), row[4], row[5], row[6]))];
    }

    /// <summary>Writes the file beside this source, not the copy beside the test program.</summary>
    public static Task WriteAsync(IEnumerable<AmountGroup> groups)
    {
        var lines = groups.Select(static group => string.Create(CultureInfo.InvariantCulture, $"{group.Key}\t{group.Payrolls}\t{group.FinalNet}\t{group.TotalCost}\t{group.Digest}"));

        return TextFile.WriteAsync(
            FileSystem.Path.Combine(RepositoryRoot(), "tests", "Turkish.HRSolutions.SalaryCalculator.Tests", "Regression", FileName),
            string.Join('\n', lines.Prepend(Header)) + "\n");
    }

    private static string RepositoryRoot()
    {
        var current = FileSystem.DirectoryInfo.New(FileSystem.Directory.GetCurrentDirectory());
        while (current is not null)
        {
            if (FileSystem.File.Exists(FileSystem.Path.Combine(current.FullName, "TurkishHRSolutions.slnx")))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException("Could not locate repository root (TurkishHRSolutions.slnx).");
    }
}
