namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// A calendar month as one number, for example 202409 for September 2024, so that months can be compared.
/// </summary>
internal static class PayrollMonth
{
    private const int MonthsInYear = 12;

    public static int From(int year, int month) => (year * 100) + month;

    public static bool IsValid(int payrollMonth) => payrollMonth / 100 > 0 && payrollMonth % 100 is >= 1 and <= MonthsInYear;
}
