namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// A calendar month as one number, for example 202409 for September 2024, so that months can be compared.
/// </summary>
internal static class PayrollMonth
{
    private const int MonthsInYear = 12;
    private const int FirstYear = 2000;
    private const int LastYear = 2100;

    public static int From(int year, int month) => (year * 100) + month;

    public static bool IsValid(int payrollMonth) => IsYear(payrollMonth / 100) && IsMonth(payrollMonth % 100);

    /// <summary>Whether the number can be a calendar year of a payroll; anything else is a typing error.</summary>
    public static bool IsYear(int year) => year is >= FirstYear and <= LastYear;

    public static bool IsMonth(int month) => month is >= 1 and <= MonthsInYear;
}
