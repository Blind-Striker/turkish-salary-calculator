using System.Globalization;
using System.Text.Json;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// Refuses the faults in a list of a parameter file that the JSON reader accepts.
/// </summary>
internal static class ParameterList
{
    /// <exception cref="JsonException">The list has an empty entry, or two entries with the same key.</exception>
    public static void Check<T>(IEnumerable<T?> entries, string name, Func<T, object?> key)
        where T : class
    {
        var keys = new HashSet<object?>();

        foreach (var entry in entries)
        {
            if (entry is null)
            {
                throw new JsonException($"The list '{name}' has an entry without a value.");
            }

            if (!keys.Add(key(entry)))
            {
                throw new JsonException($"The list '{name}' has '{key(entry) ?? "null"}' twice.");
            }
        }
    }

    /// <exception cref="JsonException">The list is empty, or a later period stands behind an earlier one.</exception>
    public static void CheckPeriods<T>(IReadOnlyCollection<T> periods, string name, Func<T, int> start)
    {
        CheckNotEmpty(periods, name);

        if (!periods.Select(start).SequenceEqual(periods.Select(start).OrderDescending()))
        {
            throw new JsonException($"The list '{name}' must start with the latest period.");
        }
    }

    /// <exception cref="JsonException">The value is not a month such as 202409.</exception>
    public static void CheckMonth(int? payrollMonth, string name)
    {
        if (payrollMonth is { } value && !PayrollMonth.IsValid(value))
        {
            throw new JsonException(string.Create(CultureInfo.InvariantCulture, $"'{name}' must be a month such as 202409, but it is {value}."));
        }
    }

    /// <exception cref="JsonException">A period of the additional AGI is empty, ends before it starts, or starts before the one above it ends.</exception>
    public static void CheckSpans(IEnumerable<AdditionalAgiPeriod?> periods)
    {
        const string name = "additionalAgi";
        var previousLastMonth = 0;

        foreach (var period in periods)
        {
            CheckMonth(period?.FirstMonth, name);
            CheckMonth(period?.LastMonth, name);

            if (period is null || period.FirstMonth <= previousLastMonth || period.LastMonth < period.FirstMonth)
            {
                throw new JsonException($"The list '{name}' must have its periods in order, without an overlap.");
            }

            previousLastMonth = period.LastMonth;
        }
    }

    /// <exception cref="JsonException">The brackets are not in ascending order, or not exactly the last one has no limit.</exception>
    public static void CheckBrackets(IReadOnlyList<TaxSlice> brackets, string name)
    {
        CheckNotEmpty(brackets, name);

        for (var i = 0; i < brackets.Count; i++)
        {
            var isLast = i == brackets.Count - 1;
            if (isLast != (brackets[i].Ceil is null) || (!isLast && brackets[i].Ceil <= (i == 0 ? 0m : brackets[i - 1].Ceil)))
            {
                throw new JsonException($"The list '{name}' must have rising limits and one last bracket without a limit.");
            }
        }
    }

    /// <exception cref="JsonException">The list is empty.</exception>
    public static void CheckNotEmpty<T>(IReadOnlyCollection<T> entries, string name)
    {
        if (entries.Count == 0)
        {
            throw new JsonException($"The list '{name}' is empty.");
        }
    }
}
