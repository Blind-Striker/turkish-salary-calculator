using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Builders;

/// <summary>
/// Everything a request holds beside its months. The fluent calls and the request builder collect it and make the request from it.
/// </summary>
/// <param name="Mode">What the entered salary means.</param>
/// <param name="Year">The calendar year.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct CalculationSettings(CalculationMode Mode, int Year)
{
    public EmployeeTypeId EmployeeType { get; init; }

    public DisabilityDegreeId Disability { get; init; }

    public bool IsPensioner { get; init; }

    /// <summary>The opposite of the setting of the request, so that the zeros of a default value mean its default.</summary>
    public bool IsMinWageExemptionOff { get; init; }

    public EmployerSector? EmployerDiscount { get; init; }

    public AgiSettings? Agi { get; init; }

    /// <summary>The education alone, because an <see cref="RnDSettings"/> here would allocate before the request exists.</summary>
    public EducationTypeId? Education { get; init; }

    public bool IsAgiIncludedInNet { get; init; }

    /// <summary>Makes the request, or one that the calculation refuses with <paramref name="monthErrors"/>.</summary>
    public SalaryCalculationRequest ToRequest(IReadOnlyList<MonthlyInput> months, IReadOnlyList<Error> monthErrors) => new(
        Mode,
        Year,
        months,
        EmployeeType,
        Disability,
        IsPensioner,
        !IsMinWageExemptionOff,
        EmployerDiscount,
        Agi,
        Education is { } education ? new RnDSettings(education) : null,
        IsAgiIncludedInNet)
    {
        MonthErrors = monthErrors,
    };
}
