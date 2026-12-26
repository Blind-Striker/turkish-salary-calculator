using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Models;

/// <summary>
/// The amounts of a month that decide the net salary.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct EmployeeFigures
{
    /// <summary>The gross salary of a full month.</summary>
    public required decimal FullMonthGrossSalary { get; init; }

    /// <summary>The gross salary for the worked days.</summary>
    public required decimal GrossSalary { get; init; }

    public required decimal SgkBase { get; init; }

    public required decimal SgkDeduction { get; init; }

    public required decimal UnemploymentInsuranceDeduction { get; init; }

    public required decimal IncomeTaxBase { get; init; }

    public required IncomeTaxResult IncomeTax { get; init; }

    public required decimal IncomeTaxExemption { get; init; }

    public required decimal StampTax { get; init; }

    public required decimal StampTaxExemption { get; init; }

    /// <summary>The stamp tax that the employer keeps. Since 2022 it counts in the net salary, so it belongs here.</summary>
    public required decimal EmployerStampTaxExemption { get; init; }

    public required decimal AgiAmount { get; init; }

    public required decimal NetSalary { get; init; }
}
