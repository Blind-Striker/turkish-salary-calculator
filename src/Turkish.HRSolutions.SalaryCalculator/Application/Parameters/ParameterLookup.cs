namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Finds an entry of a parameter list by its number. The lists are too short for a dictionary: the longest has twelve entries.
/// </summary>
internal static class ParameterLookup
{
    /// <param name="entries">The entries. The search starts at the last one, because most payrolls are of the latest year.</param>
    /// <param name="keyOf">The number of an entry, as a static lambda, so that a calculation allocates nothing here.</param>
    /// <param name="key">The number to find.</param>
    public static T? Find<T>(ReadOnlySpan<T> entries, Func<T, int> keyOf, int key)
        where T : class
    {
        for (var i = entries.Length - 1; i >= 0; i--)
        {
            if (keyOf(entries[i]) == key)
            {
                return entries[i];
            }
        }

        return null;
    }
}
