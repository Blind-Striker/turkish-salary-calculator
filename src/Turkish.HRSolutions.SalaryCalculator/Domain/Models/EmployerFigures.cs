using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Models;

/// <summary>
/// The amounts of a month that decide the employer cost but not the net salary.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct EmployerFigures
{
    public required decimal EmployeeSgkExemption { get; init; }

    public required decimal EmployeeUnemploymentInsuranceExemption { get; init; }

    public required decimal StampTax { get; init; }

    public required decimal SgkDeduction { get; init; }

    public required decimal SgkExemption { get; init; }

    public required decimal UnemploymentInsuranceDeduction { get; init; }

    public required decimal UnemploymentInsuranceExemption { get; init; }

    public required decimal IncomeTaxExemption { get; init; }

    /// <summary>
    /// What the month costs the employer. The operations have the order of <c>MonthlyBreakdown.EmployerTotalCost</c>,
    /// so that the search aims at the amount that the caller gets.
    /// </summary>
    public decimal TotalCost(in EmployeeFigures employee)
    {
        var sgkCost = employee.SgkDeduction - EmployeeSgkExemption
                      + (employee.UnemploymentInsuranceDeduction - EmployeeUnemploymentInsuranceExemption)
                      + (SgkDeduction - SgkExemption)
                      + (UnemploymentInsuranceDeduction - UnemploymentInsuranceExemption);
        var incomeTax = employee.IncomeTax.Amount - IncomeTaxExemption - employee.IncomeTaxExemption - employee.AgiAmount;

        return employee.NetSalary + employee.AgiAmount + sgkCost + StampTax + incomeTax;
    }
}
