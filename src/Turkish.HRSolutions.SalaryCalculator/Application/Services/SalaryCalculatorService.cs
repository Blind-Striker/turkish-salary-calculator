using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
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
internal sealed class SalaryCalculatorService(SalaryParameters parameters) : ISalaryCalculator
{
    private readonly RequestValidator _validator = new(parameters);

    /// <inheritdoc />
    public SalaryParameters Parameters { get; } = parameters;

    /// <inheritdoc />
    public Result<YearlySalarySnapshot> Calculate(SalaryCalculationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validation = _validator.Validate(request);
        if (validation is not { Result.IsSuccess: true, Year: { } year, EmployeeType: { } employeeType })
        {
            return Result<YearlySalarySnapshot>.Failure(validation.Result.Errors);
        }

        var yearly = new EmployeeYearlyParameters
        {
            Year = year,
            Constants = Parameters.Constants.CalculationConstants,
            EmployeeType = employeeType,

            // Parameters without the standard type are refused when they are made.
            StandardEmployeeType = Parameters.FindEmployeeType(EmployeeTypeId.Standard)!,
            EducationType = Parameters.FindEducationType(request.RnD?.Education ?? EducationTypeId.OtherRnDPersonnel),
            AgiRate = Parameters.FindAgiRate(request.Agi?.SpouseStatus ?? SpouseStatus.Unmarried, request.Agi?.NumberOfChildren ?? 0),
            BasicAgiRate = Parameters.FindAgiRate(SpouseStatus.Unmarried, numberOfChildren: 0),
            DisabilityDegree = request.Disability.Value,
            IsPensioner = request.IsPensioner,
            ApplyMinWageTaxExemption = request.ApplyMinWageExemption,
            DiscountSector = request.EmployerDiscount,
            IsAgiCalculationEnabled = request.Agi is not null,
            IsAgiIncludedInNet = request.IsAgiIncludedInNet,
        };

        try
        {
            var result = YearCalculator.Calculate(Parameters, yearly, request.Mode, request.Months);

            return result.IsSuccess && validation.Result.Errors.Count > 0
                ? Result<YearlySalarySnapshot>.Success(result.Value, validation.Result.Errors)
                : result;
        }
        catch (Exception ex)
        {
            return Result<YearlySalarySnapshot>.Failure(ErrorCode.UnexpectedError, "Unhandled exception during salary calculation.", ex);
        }
    }
}
