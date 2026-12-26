namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Finds an entry of a parameter list by its number. The lists are too short for a dictionary: the longest that ships has twelve entries.
/// </summary>
internal static class ParameterLookup
{
    /// <param name="entries">The entries.</param>
    /// <param name="keyOf">The number of an entry, as a static lambda, so that a calculation allocates nothing here.</param>
    /// <param name="key">The number to find.</param>
    public static T? Find<T>(ReadOnlySpan<T> entries, Func<T, int> keyOf, int key)
        where T : class
    {
        foreach (var entry in entries)
        {
            if (keyOf(entry) == key)
            {
                return entry;
            }
        }

        return null;
    }
}
