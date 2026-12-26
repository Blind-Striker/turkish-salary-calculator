namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Result of comparing a single field between expected and actual values.
/// </summary>
public sealed record FieldComparisonResult(
    string FieldName,
    decimal Expected,
    decimal Actual,
    decimal Difference,
    bool Passed
);
