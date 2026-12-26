namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The amounts of one month, in the order of the columns after "month" in the data file.
/// </summary>
public sealed record ReferenceMonth(int Month, IReadOnlyList<decimal> Amounts);
