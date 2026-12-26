using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;

/// <summary>
/// Everything that stays the same in all twelve months of a calculation.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct EmployeeYearlyParameters
{
    public required YearParameter Year { get; init; }

    public required CalculationConstant Constants { get; init; }

    public required EmployeeTypeConstant EmployeeType { get; init; }

    /// <summary>The minimum wage exemption is computed for a standard employee, whatever the employee type is.</summary>
    public required EmployeeTypeConstant StandardEmployeeType { get; init; }

    /// <summary>The education of an R&amp;D employee, or null when the parameters do not know it.</summary>
    public required EmployeeEducationTypeConstant? EducationType { get; init; }

    public required decimal AgiRate { get; init; }

    /// <summary>The AGI rate of an unmarried employee without children, from which the additional AGI is computed.</summary>
    public required decimal BasicAgiRate { get; init; }

    public required int DisabilityDegree { get; init; }

    public required bool IsPensioner { get; init; }

    public required bool ApplyMinWageTaxExemption { get; init; }

    /// <summary>The sector whose employer discount applies, or null without a discount.</summary>
    public required EmployerSector? DiscountSector { get; init; }

    public required bool IsAgiCalculationEnabled { get; init; }

    public required bool IsAgiIncludedInNet { get; init; }
}
