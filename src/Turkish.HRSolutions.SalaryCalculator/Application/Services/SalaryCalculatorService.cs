using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Validation;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Services;

/// <summary>
/// Checks a request, looks up its parameters and calculates the year.
/// </summary>
internal sealed class SalaryCalculatorService(IYearParameterProvider yearProvider, ICalculationConstantsProvider constantsProvider) : ISalaryCalculator
{
    private readonly RequestValidator _validator = new(yearProvider, constantsProvider);

    /// <inheritdoc />
    public IYearParameterProvider YearProvider { get; } = yearProvider;

    /// <inheritdoc />
    public ICalculationConstantsProvider ConstantsProvider { get; } = constantsProvider;

    /// <inheritdoc />
    public Result<YearlySalarySnapshot> Calculate(SalaryCalculationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validation = _validator.Validate(request);
        if (validation.IsFailure)
        {
            return Result<YearlySalarySnapshot>.Failure(validation.Errors);
        }

        // The validation found the year, the employee type and the disability degree, and a calculator is not made without the
        // standard type. So these lookups succeed.
        var yearParam = YearProvider.GetParameter(request.Year)!;
        var employeeType = ConstantsProvider.GetEmployeeType(request.EmployeeType)!;
        var standardType = ConstantsProvider.GetEmployeeType(EmployeeTypeId.Standard)!;
        var disability = ConstantsProvider.GetDisability(request.Disability)!;
        var educationType = request.RnD?.Education ?? EducationTypeId.OtherRnDPersonnel;
        var agiRate = ConstantsProvider.GetAgiRate(
            request.Agi?.SpouseStatus ?? SpouseStatus.Unmarried,
            request.Agi?.NumberOfChildren ?? 0);

        var parameters = new EmployeeYearlyParameters
        {
            Year = yearParam,
            Constants = ConstantsProvider.Constants,
            EmployeeType = employeeType,
            StandardEmployeeType = standardType,
            EducationType = ConstantsProvider.GetEducationType(educationType),
            AgiRate = agiRate,
            BasicAgiRate = ConstantsProvider.GetAgiRate(SpouseStatus.Unmarried, 0),
            DisabilityDegree = disability.Degree,
            IsPensioner = request.IsPensioner,
            ApplyMinWageTaxExemption = request.ApplyMinWageExemption,
            DiscountSector = request.EmployerDiscount,
            IsAgiCalculationEnabled = request.Agi is not null,
            IsAgiIncludedInNet = request.IsAgiIncludedInNet,
        };

        try
        {
            var result = YearCalculator.Calculate(parameters, request.Mode, request.Months);

            return result.IsSuccess && validation.Errors.Count > 0
                ? Result<YearlySalarySnapshot>.Success(result.Value, validation.Errors)
                : result;
        }
        catch (Exception ex)
        {
            return Result<YearlySalarySnapshot>.Failure(ErrorCode.UnexpectedError, "Unhandled exception during salary calculation.", ex);
        }
    }
}
