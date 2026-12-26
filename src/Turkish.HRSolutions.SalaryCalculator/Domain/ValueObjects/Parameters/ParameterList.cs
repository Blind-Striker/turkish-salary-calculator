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

    /// <exception cref="JsonException">The list is empty.</exception>
    public static void CheckNotEmpty<T>(IReadOnlyCollection<T> entries, string name)
    {
        if (entries.Count == 0)
        {
            throw new JsonException($"The list '{name}' is empty.");
        }
    }
}
