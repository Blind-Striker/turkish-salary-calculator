using System.Globalization;
using Testably.Abstractions;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The tab-separated results of public calculators: the input columns first, then the month, then its amounts.
/// </summary>
internal static class ReferenceFile
{
    private static readonly RealFileSystem FileSystem = new();

    /// <summary>One group of rows for each input; the key is the name of the scenario.</summary>
    public static IEnumerable<IGrouping<string, string[]>> ReadScenarios(string fileName, int inputColumns) => FileSystem.File
        .ReadLines(FileSystem.Path.Combine(AppContext.BaseDirectory, "Reference", fileName))
        .Skip(1)
        .Select(static line => line.Split('\t'))
        .GroupBy(row => string.Join(' ', row[..inputColumns]), StringComparer.Ordinal);

    public static ReferenceMonth ReadMonth(string[] row, int inputColumns) => new(Integer(row[inputColumns]), [.. row[(inputColumns + 1)..].Select(Amount)]);

    /// <summary>Compares every month of the file with the answer, or says why there is no answer.</summary>
    public static IEnumerable<string> Differences(
        Result<YearlySalarySnapshot> answer,
        IEnumerable<ReferenceMonth> months,
        Func<ReferenceMonth, MonthlyBreakdown, IEnumerable<string>> compare)
    {
        ArgumentNullException.ThrowIfNull(answer);

        return answer.IsFailure
            ? ["refused: " + string.Join("; ", answer.Errors.Select(static error => error.Message))]
            : months.SelectMany(month => compare(month, answer.Value.MonthlyBreakdowns[month.Month - 1]));
    }

    /// <summary>Compares fields, in the order of the columns, with the amounts of the file.</summary>
    public static IEnumerable<string> Differences(ReferenceMonth expected, (string Name, decimal Actual, decimal Tolerance)[] fields) => fields
        .Select((field, column) => (field.Name, field.Actual, field.Tolerance, Expected: expected.Amounts[column]))
        .Where(static field => Math.Abs(field.Actual - field.Expected) > field.Tolerance)
        .Select(field => string.Create(CultureInfo.InvariantCulture, $"month {expected.Month} {field.Name}: expected {field.Expected}, actual {field.Actual:F2}"));

    public static int Integer(string value) => int.Parse(value, CultureInfo.InvariantCulture);

    /// <summary>Without group separators, because "4000,0" would be read as 40000.</summary>
    public static decimal Amount(string value) => decimal.Parse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
}
