using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Application.Validation;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Services;

/// <summary>
/// Answers what the parameters offer: years, employee types and the settings that have an effect.
/// </summary>
internal sealed class SalaryCalculatorMetadataService(IYearParameterProvider yearProvider, ICalculationConstantsProvider constantsProvider)
    : ISalaryCalculatorMetadata
{
    /// <inheritdoc />
    public IReadOnlyList<int> GetAvailableYears() => yearProvider.AvailableYears;

    /// <inheritdoc />
    public IReadOnlyList<EmployeeTypeInfo> GetEmployeeTypes(int? year = null)
    {
        return
        [
            .. constantsProvider
                .AllEmployeeTypes
                .Where(t => t.Show && (year is null || t.ExistsInYear(year.Value)))
                .OrderBy(t => t.Order)
                .Select(t => new EmployeeTypeInfo(EmployeeTypeId.FromId(t.Id), t.Text, t.Desc)),
        ];
    }

    /// <inheritdoc />
    public IReadOnlyList<EducationTypeInfo> GetEducationTypes()
    {
        return
        [
            .. constantsProvider
                .AllEducationTypes
                .Select(t => new EducationTypeInfo(EducationTypeId.FromId(t.Id), t.Text)),
        ];
    }

    /// <inheritdoc />
    public IReadOnlyList<DisabilityDegreeInfo> GetDisabilityDegrees()
    {
        // Return static list of disability degrees
        // These are fixed by Turkish law (None, 1st, 2nd, 3rd degree)
        return
        [
            new DisabilityDegreeInfo(DisabilityDegreeId.None, "Engelli Değil"),
            new DisabilityDegreeInfo(DisabilityDegreeId.First, "1. Derece Engelli"),
            new DisabilityDegreeInfo(DisabilityDegreeId.Second, "2. Derece Engelli"),
            new DisabilityDegreeInfo(DisabilityDegreeId.Third, "3. Derece Engelli"),
        ];
    }

    /// <inheritdoc />
    public Result<CapabilityInfo> GetCapabilities(int year, EmployeeTypeId? employeeType = null, bool isPensioner = false,
        CalculationMode mode = CalculationMode.GrossToNet)
    {
        if (yearProvider.GetParameter(year) is not { } yearParameter)
        {
            return Result<CapabilityInfo>.Failure(
                ErrorCode.YearNotSupported, string.Create(CultureInfo.InvariantCulture, $"Year {year} is not supported."));
        }

        var typeId = employeeType ?? EmployeeTypeId.Standard;
        if (constantsProvider.GetEmployeeType(typeId) is not { } typeConstant)
        {
            return Result<CapabilityInfo>.Failure(
                ErrorCode.InvalidEmployeeType, string.Create(CultureInfo.InvariantCulture, $"Employee type {typeId.Value} is not defined."));
        }

        if (!typeConstant.ExistsInYear(year))
        {
            return Result<CapabilityInfo>.Failure(
                ErrorCode.EmployeeTypeNotAvailable, string.Create(CultureInfo.InvariantCulture, $"Employee type {typeId.Value} does not exist in {year}."));
        }

        return Result<CapabilityInfo>.Success(CapabilityPolicy.Resolve(typeConstant, yearParameter, isPensioner, mode));
    }

    /// <inheritdoc />
    public bool IsCapabilityAvailable(Capability capability, int year, EmployeeTypeId? employeeType = null, bool isPensioner = false,
        CalculationMode mode = CalculationMode.GrossToNet)
    {
        var result = GetCapabilities(year, employeeType, isPensioner, mode);
        return result.IsSuccess && result.Value.IsAvailable(capability);
    }
}
