namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

/// <summary>
/// The sector of the workplace. It decides how many points the employer discount takes off the SGK premium.
/// </summary>
public enum EmployerSector
{
    /// <summary>Every sector except manufacturing: 5 points until January 2025, 4 in 2025 and 2 from 2026.</summary>
    Other = 1,

    /// <summary>Manufacturing: 5 points.</summary>
    Manufacturing = 2,
}
