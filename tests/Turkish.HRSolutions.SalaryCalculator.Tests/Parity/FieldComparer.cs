namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Compares amounts. Two amounts are equal when they differ by at most one kuruş, whatever their size.
/// </summary>
public static class FieldComparer
{
    private const decimal OneKurus = 0.01m;

    /// <summary>
    /// Compares two values and returns whether they are equal within one kuruş.
    /// </summary>
    public static bool AreEqual(decimal expected, decimal actual) => Math.Abs(expected - actual) <= OneKurus;

    /// <summary>
    /// Compares a field and returns a detailed result.
    /// </summary>
    public static FieldComparisonResult Compare(string fieldName, decimal expected, decimal actual)
    {
        var difference = actual - expected;
        var passed = AreEqual(expected, actual);

        return new FieldComparisonResult(
            FieldName: fieldName,
            Expected: expected,
            Actual: actual,
            Difference: difference,
            Passed: passed);
    }
}
