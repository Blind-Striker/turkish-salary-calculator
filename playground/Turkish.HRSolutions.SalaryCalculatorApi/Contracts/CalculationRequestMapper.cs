using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

// ═══════════════════════════════════════════════════════════════════════════════
// Mapping Extensions - Convert API DTOs to library types
// ═══════════════════════════════════════════════════════════════════════════════

/// <summary>
/// Extension methods for converting API DTOs to library types.
/// </summary>
internal static class CalculationRequestMapper
{
    /// <summary>
    /// Maps the API DTO to a library SalaryCalculationRequest.
    /// </summary>
    public static Result<SalaryCalculationRequest> ToLibraryRequest(this CalculationRequestDto dto)
    {
        var mode = ParseMode(dto.Mode);
        if (mode is null)
        {
            return Result<SalaryCalculationRequest>.Failure(
                ErrorCode.InvalidCalculationMode,
                $"Invalid calculation mode: '{dto.Mode}'. Use 'gross-to-net', 'net-to-gross', or 'total-to-gross'.");
        }

        if (dto.Months is null || dto.Months.Count == 0)
        {
            return Result<SalaryCalculationRequest>.Failure(
                ErrorCode.InvalidMonthCount,
                "Monthly input data is required. Provide 12 monthly entries.");
        }

        // Convert months (1-indexed to 0-indexed for AllMonths array)
        var months = dto.Months.Select(m => new MonthlyInput(
            MonthsOfYear.AllMonths[m.Month - 1],
            m.Salary,
            m.WorkedDays,
            m.RnDDays)).ToArray();

        return Result<SalaryCalculationRequest>.Success(new SalaryCalculationRequest(
            Mode: mode.Value,
            Year: dto.Year,
            Months: months,
            EmployeeType: dto.EmployeeTypeId.HasValue ? EmployeeTypeId.FromId(dto.EmployeeTypeId.Value) : default,
            Disability: dto.DisabilityDegreeId.HasValue ? DisabilityDegreeId.FromDegree(dto.DisabilityDegreeId.Value) : default,
            IsPensioner: dto.IsPensioner,
            ApplyMinWageExemption: dto.ApplyMinWageExemption,
            Apply5746Discount: dto.Apply5746Discount,
            Agi: dto.Agi?.ToLibrarySettings(),
            RnD: dto.RnD?.ToLibrarySettings(),
            IsAgiIncludedInNet: dto.IsAgiIncludedInNet));
    }

    /// <summary>
    /// Maps the uniform API DTO to a library SalaryCalculationRequest.
    /// </summary>
    public static Result<SalaryCalculationRequest> ToLibraryRequest(this UniformCalculationRequestDto dto)
    {
        var mode = ParseMode(dto.Mode);
        if (mode is null)
        {
            return Result<SalaryCalculationRequest>.Failure(
                ErrorCode.InvalidCalculationMode,
                $"Invalid calculation mode: '{dto.Mode}'. Use 'gross-to-net', 'net-to-gross', or 'total-to-gross'.");
        }

        // Create uniform months
        var months = MonthlyInput.Uniform(dto.Salary, dto.WorkedDays, dto.RnDDays);

        return Result<SalaryCalculationRequest>.Success(new SalaryCalculationRequest(
            Mode: mode.Value,
            Year: dto.Year,
            Months: months,
            EmployeeType: dto.EmployeeTypeId.HasValue ? EmployeeTypeId.FromId(dto.EmployeeTypeId.Value) : default,
            Disability: dto.DisabilityDegreeId.HasValue ? DisabilityDegreeId.FromDegree(dto.DisabilityDegreeId.Value) : default,
            IsPensioner: dto.IsPensioner,
            ApplyMinWageExemption: dto.ApplyMinWageExemption,
            Apply5746Discount: dto.Apply5746Discount,
            Agi: dto.Agi?.ToLibrarySettings(),
            RnD: dto.RnD?.ToLibrarySettings(),
            IsAgiIncludedInNet: dto.IsAgiIncludedInNet));
    }

    /// <summary>
    /// Maps AGI settings DTO to library type.
    /// </summary>
    public static AgiSettings ToLibrarySettings(this AgiSettingsDto dto) => new(ParseSpouseStatus(dto.SpouseStatus), dto.NumberOfChildren, dto.IncludeInTax);

    /// <summary>
    /// Maps R&amp;D settings DTO to library type.
    /// </summary>
    public static RnDSettings ToLibrarySettings(this RnDSettingsDto dto) => new(EducationTypeId.FromId(dto.EducationTypeId));

    private static CalculationMode? ParseMode(string? mode) => mode?.ToLowerInvariant() switch
    {
        "gross-to-net" or "grosstonet" => CalculationMode.GrossToNet,
        "net-to-gross" or "nettogross" => CalculationMode.NetToGross,
        "total-to-gross" or "totaltogross" => CalculationMode.TotalToGross,
        _ => null,
    };

    private static SpouseStatus ParseSpouseStatus(string? status) => status?.ToLowerInvariant() switch
    {
        "spouse-working" or "spouseworking" => SpouseStatus.SpouseWorking,
        "spouse-not-working" or "spousenotworking" => SpouseStatus.SpouseNotWorking,
        _ => SpouseStatus.Unmarried,
    };
}
