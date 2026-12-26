namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Immutable snapshot of a complete year's salary calculation.
/// </summary>
/// <remarks>
/// Totals are stored. Averages divide a total by the months with a salary, so a month without work does not lower them.
/// </remarks>
public sealed record YearlySalarySnapshot
{
    private const int MonthsInHalfYear = 6;

    // ═══════════════════════════════════════════════════════════════
    // Metadata
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// The calculation year.
    /// </summary>
    public required int Year { get; init; }

    /// <summary>
    /// The <see cref="SalaryParameters.Revision"/> of the wages, brackets and rates behind this result, so that a payroll can be
    /// traced to its data later. Empty in a snapshot that no calculator made.
    /// </summary>
    public string ParameterRevision
    {
        get => field ?? Parameters?.Revision ?? string.Empty;
        init;
    }

    /// <summary>The parameters that the calculator used. Their revision is worked out only when somebody reads it.</summary>
    internal SalaryParameters? Parameters { get; init; }

    /// <summary>
    /// Detailed breakdown for each month.
    /// </summary>
    public required IReadOnlyList<MonthlyBreakdown> MonthlyBreakdowns { get; init; }

    /// <summary>
    /// The breakdown of one month, for example <c>snapshot[MonthsOfYear.March]</c>.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the month is not set.</exception>
    public MonthlyBreakdown this[MonthsOfYear month] => month.IsDefault
        ? throw new ArgumentOutOfRangeException(nameof(month), "The month is not set.")
        : MonthlyBreakdowns[month.Number - 1];

    // ═══════════════════════════════════════════════════════════════
    // Work Days (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total work days for the year.
    /// </summary>
    public required decimal TotalWorkDays { get; init; }

    /// <summary>
    /// Average work days per calculated month.
    /// </summary>
    public decimal AvgWorkDays => PerCalculatedMonth(TotalWorkDays);

    /// <summary>
    /// Total R&amp;D work days for the year.
    /// </summary>
    public required decimal TotalResearchAndDevelopmentWorkedDays { get; init; }

    /// <summary>
    /// Average R&amp;D work days per calculated month.
    /// </summary>
    public decimal AvgResearchAndDevelopmentWorkedDays => PerCalculatedMonth(TotalResearchAndDevelopmentWorkedDays);

    // ═══════════════════════════════════════════════════════════════
    // Gross Salary (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total calculated gross salary for the year.
    /// </summary>
    public required decimal CalculatedGrossSalary { get; init; }

    /// <summary>
    /// Average calculated gross salary per calculated month.
    /// </summary>
    public decimal AvgCalculatedGrossSalary => PerCalculatedMonth(CalculatedGrossSalary);

    // ═══════════════════════════════════════════════════════════════
    // Employee SGK (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total employee SGK deduction for the year.
    /// </summary>
    public required decimal EmployeeSgkDeduction { get; init; }

    /// <summary>
    /// Average employee SGK deduction per calculated month.
    /// </summary>
    public decimal AvgEmployeeSgkDeduction => PerCalculatedMonth(EmployeeSgkDeduction);

    /// <summary>
    /// Total employee SGK exemption for the year.
    /// </summary>
    public required decimal EmployeeSgkExemption { get; init; }

    /// <summary>
    /// Average employee SGK exemption per calculated month.
    /// </summary>
    public decimal AvgEmployeeSgkExemption => PerCalculatedMonth(EmployeeSgkExemption);

    /// <summary>
    /// Total final employee SGK deduction for the year.
    /// </summary>
    public required decimal EmployeeFinalSgkDeduction { get; init; }

    /// <summary>
    /// Average final employee SGK deduction per calculated month.
    /// </summary>
    public decimal AvgEmployeeFinalSgkDeduction => PerCalculatedMonth(EmployeeFinalSgkDeduction);

    // ═══════════════════════════════════════════════════════════════
    // Employee Unemployment Insurance (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total employee unemployment insurance deduction for the year.
    /// </summary>
    public required decimal EmployeeUnemploymentInsuranceDeduction { get; init; }

    /// <summary>
    /// Average employee unemployment insurance deduction per calculated month.
    /// </summary>
    public decimal AvgEmployeeUnemploymentInsuranceDeduction => PerCalculatedMonth(EmployeeUnemploymentInsuranceDeduction);

    /// <summary>
    /// Total employee unemployment insurance exemption for the year.
    /// </summary>
    public required decimal EmployeeUnemploymentInsuranceExemption { get; init; }

    /// <summary>
    /// Average employee unemployment insurance exemption per calculated month.
    /// </summary>
    public decimal AvgEmployeeUnemploymentInsuranceExemption => PerCalculatedMonth(EmployeeUnemploymentInsuranceExemption);

    // ═══════════════════════════════════════════════════════════════
    // Income Tax (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total employee income tax for the year.
    /// </summary>
    public required decimal EmployeeIncomeTax { get; init; }

    /// <summary>
    /// Average employee income tax per calculated month.
    /// </summary>
    public decimal AvgEmployeeIncomeTax => PerCalculatedMonth(EmployeeIncomeTax);

    /// <summary>
    /// Total employee minimum wage tax exemption for the year.
    /// </summary>
    public required decimal EmployeeMinWageTaxExemptionAmount { get; init; }

    /// <summary>
    /// Average employee minimum wage tax exemption per calculated month.
    /// </summary>
    public decimal AvgEmployeeMinWageTaxExemptionAmount => PerCalculatedMonth(EmployeeMinWageTaxExemptionAmount);

    // ═══════════════════════════════════════════════════════════════
    // Stamp Tax (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total stamp tax for the year.
    /// </summary>
    public required decimal StampTax { get; init; }

    /// <summary>
    /// Average stamp tax per calculated month.
    /// </summary>
    public decimal AvgStampTax => PerCalculatedMonth(StampTax);

    /// <summary>
    /// Total employer stamp tax for the year.
    /// </summary>
    public required decimal EmployerStampTax { get; init; }

    /// <summary>
    /// Average employer stamp tax per calculated month.
    /// </summary>
    public decimal AvgEmployerStampTax => PerCalculatedMonth(EmployerStampTax);

    /// <summary>
    /// Total employer stamp tax exemption for the year.
    /// </summary>
    public required decimal EmployerStampTaxExemption { get; init; }

    /// <summary>
    /// Average employer stamp tax exemption per calculated month.
    /// </summary>
    public decimal AvgEmployerStampTaxExemption => PerCalculatedMonth(EmployerStampTaxExemption);

    /// <summary>
    /// Total stamp tax exemption for the year.
    /// </summary>
    public required decimal TotalStampTaxExemption { get; init; }

    /// <summary>
    /// Average stamp tax exemption per calculated month.
    /// </summary>
    public decimal AvgTotalStampTaxExemption => PerCalculatedMonth(TotalStampTaxExemption);

    // ═══════════════════════════════════════════════════════════════
    // Net Salary & AGI (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total net salary for the year.
    /// </summary>
    public required decimal NetSalary { get; init; }

    /// <summary>
    /// Average net salary per calculated month.
    /// </summary>
    public decimal AvgNetSalary => PerCalculatedMonth(NetSalary);

    /// <summary>
    /// Total AGI amount for the year.
    /// </summary>
    public required decimal AgiAmount { get; init; }

    /// <summary>
    /// Average AGI amount per calculated month.
    /// </summary>
    public decimal AvgAgiAmount => PerCalculatedMonth(AgiAmount);

    /// <summary>
    /// Total final net salary for the year.
    /// </summary>
    public required decimal FinalNetSalary { get; init; }

    /// <summary>
    /// Average final net salary per calculated month.
    /// </summary>
    public decimal AvgFinalNetSalary => PerCalculatedMonth(FinalNetSalary);

    // ═══════════════════════════════════════════════════════════════
    // Employer SGK (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total employer SGK deduction for the year.
    /// </summary>
    public required decimal EmployerSgkDeduction { get; init; }

    /// <summary>
    /// Average employer SGK deduction per calculated month.
    /// </summary>
    public decimal AvgEmployerSgkDeduction => PerCalculatedMonth(EmployerSgkDeduction);

    /// <summary>
    /// Total employer SGK exemption for the year.
    /// </summary>
    public required decimal EmployerSgkExemption { get; init; }

    /// <summary>
    /// Average employer SGK exemption per calculated month.
    /// </summary>
    public decimal AvgEmployerSgkExemption => PerCalculatedMonth(EmployerSgkExemption);

    /// <summary>
    /// Total employer SGK cost for the year.
    /// </summary>
    public required decimal EmployerTotalSgkCost { get; init; }

    /// <summary>
    /// Average employer SGK cost per calculated month.
    /// </summary>
    public decimal AvgEmployerTotalSgkCost => PerCalculatedMonth(EmployerTotalSgkCost);

    // ═══════════════════════════════════════════════════════════════
    // Employer Unemployment Insurance (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total employer unemployment insurance deduction for the year.
    /// </summary>
    public required decimal EmployerUnemploymentInsuranceDeduction { get; init; }

    /// <summary>
    /// Average employer unemployment insurance deduction per calculated month.
    /// </summary>
    public decimal AvgEmployerUnemploymentInsuranceDeduction => PerCalculatedMonth(EmployerUnemploymentInsuranceDeduction);

    /// <summary>
    /// Total employer unemployment insurance exemption for the year.
    /// </summary>
    public required decimal EmployerUnemploymentInsuranceExemption { get; init; }

    /// <summary>
    /// Average employer unemployment insurance exemption per calculated month.
    /// </summary>
    public decimal AvgEmployerUnemploymentInsuranceExemption => PerCalculatedMonth(EmployerUnemploymentInsuranceExemption);

    // ═══════════════════════════════════════════════════════════════
    // Employer Income Tax (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total employer final income tax for the year.
    /// </summary>
    public required decimal EmployerFinalIncomeTax { get; init; }

    /// <summary>
    /// Average employer final income tax per calculated month.
    /// </summary>
    public decimal AvgEmployerFinalIncomeTax => PerCalculatedMonth(EmployerFinalIncomeTax);

    /// <summary>
    /// Total employer income tax exemption for the year.
    /// </summary>
    public required decimal EmployerIncomeTaxExemptionAmount { get; init; }

    /// <summary>
    /// Average employer income tax exemption per calculated month.
    /// </summary>
    public decimal AvgEmployerIncomeTaxExemptionAmount => PerCalculatedMonth(EmployerIncomeTaxExemptionAmount);

    // ═══════════════════════════════════════════════════════════════
    // Overall Totals (Total & Average)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total SGK exemption for the year.
    /// </summary>
    public required decimal TotalSgkExemption { get; init; }

    /// <summary>
    /// Average SGK exemption per calculated month.
    /// </summary>
    public decimal AvgTotalSgkExemption => PerCalculatedMonth(TotalSgkExemption);

    /// <summary>
    /// Total employer cost for the year.
    /// </summary>
    public required decimal EmployerTotalCost { get; init; }

    /// <summary>
    /// Average employer cost per calculated month.
    /// </summary>
    public decimal AvgEmployerTotalCost => PerCalculatedMonth(EmployerTotalCost);

    // ═══════════════════════════════════════════════════════════════
    // First Half (January - June) Semester Calculations
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total worked days in the first half (January-June).
    /// </summary>
    public required int FirstHalfWorkedDays { get; init; }

    /// <summary>
    /// Employer total cost for the first half.
    /// </summary>
    public required decimal FirstHalfEmployerTotalCost { get; init; }

    /// <summary>
    /// Average employer cost for first half (skipping non-worked months).
    /// </summary>
    public decimal FirstHalfEmployerAvgTotalCostSkipNonWorked => PerMonth(FirstHalfEmployerTotalCost, CountCalculatedMonths(0, MonthsInHalfYear));

    /// <summary>
    /// Average employer cost for first half (including non-worked months).
    /// </summary>
    public decimal FirstHalfEmployerAvgTotalCostIncludeNonWorked => FirstHalfEmployerTotalCost / MonthsInHalfYear;

    /// <summary>
    /// TUBITAK average cost for first half (prorated for partial work).
    /// </summary>
    public required decimal FirstHalfTubitakAvgCost { get; init; }

    // ═══════════════════════════════════════════════════════════════
    // Second Half (July - December) Semester Calculations
    // ═══════════════════════════════════════════════════════════════

    /// <summary>
    /// Total worked days in the second half (July-December).
    /// </summary>
    public required int SecondHalfWorkedDays { get; init; }

    /// <summary>
    /// Employer total cost for the second half.
    /// </summary>
    public required decimal SecondHalfEmployerTotalCost { get; init; }

    /// <summary>
    /// Average employer cost for the second half (skipping non-worked months).
    /// </summary>
    public decimal SecondHalfEmployerAvgTotalCostSkipNonWorked => PerMonth(SecondHalfEmployerTotalCost, CountCalculatedMonths(MonthsInHalfYear, MonthlyBreakdowns.Count));

    /// <summary>
    /// Average employer cost for the second half (including non-worked months).
    /// </summary>
    public decimal SecondHalfEmployerAvgTotalCostIncludeNonWorked => SecondHalfEmployerTotalCost / MonthsInHalfYear;

    /// <summary>
    /// TUBITAK average cost for the second half (prorated for partial work).
    /// </summary>
    public required decimal SecondHalfTubitakAvgCost { get; init; }

    private decimal PerCalculatedMonth(decimal total) => PerMonth(total, CountCalculatedMonths(0, MonthlyBreakdowns.Count));

    private static decimal PerMonth(decimal total, int months) => months == 0 ? 0m : total / months;

    private int CountCalculatedMonths(int start, int end)
    {
        var count = 0;
        for (var i = start; i < Math.Min(end, MonthlyBreakdowns.Count); i++)
        {
            if (MonthlyBreakdowns[i].CalculatedGrossSalary > 0)
            {
                count++;
            }
        }

        return count;
    }
}
