namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

/// <summary>
/// The amount that is known and the one that is searched.
/// </summary>
public enum CalculationMode
{
    /// <summary>The gross wage is known.</summary>
    GrossToNet = 1,

    /// <summary>The net wage is known; the gross wage is searched.</summary>
    NetToGross = 2,

    /// <summary>The employer's total cost is known; the gross wage is searched.</summary>
    TotalToGross = 3,
}
