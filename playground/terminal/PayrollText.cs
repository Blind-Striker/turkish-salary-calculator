using System.Globalization;
using Terminal.Gui.Views;
using Turkish.HRSolutions.SalaryCalculator;

namespace Turkish.HRSolutions.Terminal;

/// <summary>Formats the library's unrounded amounts for display.</summary>
internal static class PayrollText
{
    public static EnumerableTableSource<MonthlyBreakdown> Rows(YearlySalarySnapshot year) => new(year.MonthlyBreakdowns, new(StringComparer.Ordinal)
    {
        ["Month"] = month => CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(month.Month.Number),
        ["Gross"] = month => Money(month.CalculatedGrossSalary),
        ["Net"] = month => Money(month.FinalNetSalary),
        ["Cost"] = month => Money(month.EmployerTotalCost),
    });

    public static string Summary(YearlySalarySnapshot year) => string.Create(CultureInfo.InvariantCulture,
        $"Annual · TRY   Gross {year.CalculatedGrossSalary:N2}   Net {year.FinalNetSalary:N2}   Cost {year.EmployerTotalCost:N2}\nTab: change field    ↑/↓: select month    Use a decimal point, e.g. 60000.50");

    public static string Payslip(MonthlyBreakdown month) => string.Join('\n',
        Line("Gross", month.CalculatedGrossSalary),
        Line("SGK", month.EmployeeSgkDeduction),
        Line("Unemployment", month.EmployeeUnemploymentInsuranceDeduction),
        Line("Income tax", month.EmployeeIncomeTax),
        Line("Tax exemption", month.EmployeeIncomeTaxExemptionAmount),
        Line("Stamp tax", month.StampTax),
        Line("Stamp exempt", month.EmployeeStampTaxExemption),
        Line("Net", month.FinalNetSalary),
        string.Empty,
        Line("Tax base", month.IncomeTaxBase),
        Line("Year to date", month.CumulativeIncomeTaxBase),
        Line("Employer cost", month.EmployerTotalCost));

    private static string Line(string name, decimal amount) => string.Create(CultureInfo.InvariantCulture, $"{name,-14}{amount,15:N2}");

    private static string Money(decimal amount) => amount.ToString("N2", CultureInfo.InvariantCulture);
}
