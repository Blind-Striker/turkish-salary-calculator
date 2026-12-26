namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// A scenario as a line of the file: each month is the list of its amounts, in the order of the field names.
/// </summary>
internal sealed record RecordedLine(string Id, string Description, TestInput Input, decimal[][] Months);
