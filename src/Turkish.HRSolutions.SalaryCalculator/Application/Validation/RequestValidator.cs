using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// Checks a request before the calculation. Errors stop it; warnings name settings that have no effect.
/// </summary>
internal sealed class RequestValidator(SalaryParameters parameters)
{
    private const int MonthsInYear = 12;

    private static readonly Result Valid = Result.Success();

    /// <summary>
    /// Returns a failure with every input error, or a success with the warnings, the year and the employee type.
    /// </summary>
    public ValidatedRequest Validate(SalaryCalculationRequest request)
    {
        var year = parameters.FindYear(request.Year);
        var employeeType = parameters.FindEmployeeType(request.EmployeeType);

        var issues = new List<Error>();
        CheckYear(request.Year, year, issues);
        CheckEmployeeType(request.EmployeeType, employeeType, issues);
        CheckChoices(request, issues);
        CheckMonths(request.Months, issues);

        if (year is not null && employeeType is not null && request.Months is not null)
        {
            CheckEmployeeTypeInMonths(request, employeeType, issues);
        }

        if (issues.Count > 0 || year is null || employeeType is null)
        {
            return new ValidatedRequest(Result.Failure(issues), year, employeeType);
        }

        if (request.IsPensioner && employeeType.IsHiringIncentive)
        {
            issues.Add(Error.ValidationWarning(ErrorCode.IncentiveNotApplicable, "The incentive will be ignored because the state does not support a working pensioner with it."));
        }

        CheckUnusedSettings(request, CapabilityPolicy.Resolve(employeeType, year, request.IsPensioner, request.Mode), issues);

        return new ValidatedRequest(issues.Count > 0 ? Result.Success(issues) : Valid, year, employeeType);
    }

    private void CheckYear(int year, YearParameter? parameter, List<Error> issues)
    {
        if (year == 0)
        {
            issues.Add(new Error(ErrorCode.YearNotSpecified, "Calculation year is required."));
        }
        else if (parameter is null)
        {
            issues.Add(new Error(
                ErrorCode.YearNotSupported,
                string.Create(CultureInfo.InvariantCulture, $"Year {year} is not supported. Available years: {string.Join(", ", parameters.AvailableYears)}")));
        }
    }

    private static void CheckEmployeeType(EmployeeTypeId id, EmployeeTypeConstant? employeeType, List<Error> issues)
    {
        if (id.Value == 0)
        {
            issues.Add(new Error(ErrorCode.InvalidEmployeeType, "Employee type is required."));
        }
        else if (employeeType is null)
        {
            issues.Add(new Error(ErrorCode.InvalidEmployeeType, string.Create(CultureInfo.InvariantCulture, $"Employee type {id.Value} is not defined.")));
        }
    }

    private static void CheckEmployeeTypeInMonths(SalaryCalculationRequest request, EmployeeTypeConstant employeeType, List<Error> issues)
    {
        var isAvailable = true;

        for (var i = 0; i < request.Months.Count; i++)
        {
            var month = request.Months[i];
            if (month is not { Salary: > 0, WorkedDays: > 0 })
            {
                continue;
            }

            isAvailable &= employeeType.ExistsIn(PayrollMonth.From(request.Year, month.Month.Number));

            if (month.WorkedDays < employeeType.MinWorkedDays)
            {
                issues.Add(Error.Validation(
                    ErrorCode.InvalidWorkedDays,
                    string.Create(CultureInfo.InvariantCulture, $"Month {i + 1}: Employee type {employeeType.Id} needs at least {employeeType.MinWorkedDays} worked days."),
                    string.Create(CultureInfo.InvariantCulture, $"Months[{i}].WorkedDays"),
                    month.WorkedDays));
            }
        }

        if (!isAvailable)
        {
            issues.Add(new Error(
                ErrorCode.EmployeeTypeNotAvailable,
                string.Create(CultureInfo.InvariantCulture, $"Employee type {employeeType.Id} exists only from {employeeType.FirstMonth} to {employeeType.LastMonth}, but {request.Year} has months with work outside this period.")));
        }
    }

    private void CheckChoices(SalaryCalculationRequest request, List<Error> issues)
    {
        if (!Enum.IsDefined(request.Mode))
        {
            issues.Add(new Error(ErrorCode.InvalidCalculationMode, string.Create(CultureInfo.InvariantCulture, $"Calculation mode {(int)request.Mode} is not defined.")));
        }

        if (request.EmployerDiscount is { } sector && !Enum.IsDefined(sector))
        {
            issues.Add(new Error(ErrorCode.InvalidEmployerSector, string.Create(CultureInfo.InvariantCulture, $"Employer sector {(int)sector} is not defined.")));
        }

        if (parameters.FindDisability(request.Disability) is null)
        {
            issues.Add(new Error(
                ErrorCode.InvalidDisabilityDegree,
                string.Create(CultureInfo.InvariantCulture, $"Disability degree {request.Disability.Value} is not defined.")));
        }

        if (request.Agi is { NumberOfChildren: < 0 })
        {
            issues.Add(new Error(ErrorCode.InvalidNumberOfChildren, "The number of children cannot be negative."));
        }

        if (request.RnD is { } rnd && parameters.FindEducationType(rnd.Education) is null)
        {
            issues.Add(new Error(ErrorCode.InvalidEducationType, string.Create(CultureInfo.InvariantCulture, $"Education type {rnd.Education.Value} is not defined.")));
        }
    }

    private static void CheckMonths(IReadOnlyList<MonthlyInput>? months, List<Error> issues)
    {
        if (months is null or { Count: 0 })
        {
            issues.Add(new Error(ErrorCode.InvalidMonthCount, "At least one monthly input is required."));
            return;
        }

        if (months.Count != MonthsInYear)
        {
            issues.Add(new Error(ErrorCode.InvalidMonthCount, $"Expected 12 monthly inputs, but got {months.Count}."));
        }

        for (var i = 0; i < months.Count; i++)
        {
            var month = months[i];

            if (month.Month.Number != i + 1)
            {
                issues.Add(Error.Validation(
                    ErrorCode.InvalidMonthOrder,
                    string.Create(CultureInfo.InvariantCulture, $"Month {i + 1}: The monthly inputs must be January to December in order, but this one is {(month.Month.IsDefault ? "not a month" : month.Month.Name)}."),
                    string.Create(CultureInfo.InvariantCulture, $"Months[{i}].Month"),
                    (int)month.Month.Number));
            }

            // A month without salary or without days is allowed: the employee did not work yet, or no longer.
            if (month.Salary < 0)
            {
                issues.Add(Error.Validation(
                    ErrorCode.InvalidSalaryAmount,
                    string.Create(CultureInfo.InvariantCulture, $"Month {i + 1}: Salary cannot be negative."),
                    string.Create(CultureInfo.InvariantCulture, $"Months[{i}].Salary"),
                    month.Salary));
            }

            if (month.WorkedDays is < 0 or > 30)
            {
                issues.Add(Error.Validation(
                    ErrorCode.InvalidWorkedDays,
                    string.Create(CultureInfo.InvariantCulture, $"Month {i + 1}: Worked days must be between 0 and 30."),
                    string.Create(CultureInfo.InvariantCulture, $"Months[{i}].WorkedDays"),
                    month.WorkedDays));
            }

            if (month.RnDDays < 0)
            {
                issues.Add(Error.Validation(
                    ErrorCode.InvalidRnDDays,
                    string.Create(CultureInfo.InvariantCulture, $"Month {i + 1}: R&D days cannot be negative."),
                    string.Create(CultureInfo.InvariantCulture, $"Months[{i}].RnDDays"),
                    month.RnDDays));
            }

            if (month.RnDDays > month.WorkedDays)
            {
                issues.Add(Error.Validation(
                    ErrorCode.RnDDaysExceedWorkedDays,
                    string.Create(CultureInfo.InvariantCulture, $"Month {i + 1}: R&D days ({month.RnDDays}) cannot exceed worked days ({month.WorkedDays})."),
                    string.Create(CultureInfo.InvariantCulture, $"Months[{i}].RnDDays"),
                    month.RnDDays));
            }
        }
    }

    private static void CheckUnusedSettings(SalaryCalculationRequest request, CapabilityInfo capabilities, List<Error> issues)
    {
        if (!capabilities.IsAvailable(Capability.AgiSelection) && request.Agi is not null)
        {
            issues.Add(Error.ValidationWarning(ErrorCode.AgiNotApplicable, "AGI settings will be ignored because AGI is not applicable for this configuration."));
        }

        if (!capabilities.IsAvailable(Capability.EducationType) &&
            request.RnD?.Education is not null &&
            request.RnD.Education != EducationTypeId.OtherRnDPersonnel)
        {
            issues.Add(Error.ValidationWarning(ErrorCode.EducationExemptionNotApplicable, "Education type will be ignored because education exemption is not applicable for this employee type."));
        }

        if (!capabilities.IsAvailable(Capability.EmployerDiscount) && request.EmployerDiscount is not null)
        {
            issues.Add(Error.ValidationWarning(ErrorCode.EmployerDiscountNotApplicable, "The employer discount will be ignored because it is not applicable for this configuration."));
        }

        if (!capabilities.IsAvailable(Capability.RnDDaysInput) && HasRnDDays(request.Months))
        {
            issues.Add(Error.ValidationWarning(ErrorCode.RnDDaysNotApplicable, "R&D days will be ignored because R&D exemption is not applicable for this employee type."));
        }

        if (!capabilities.IsAvailable(Capability.AgiIncludedInNet) && request.IsAgiIncludedInNet)
        {
            issues.Add(Error.ValidationWarning(ErrorCode.AgiIncludedInNetNotApplicable, "AGI included in net will be ignored because it applies only to a search from net to gross in a year with AGI."));
        }
    }

    private static bool HasRnDDays(IReadOnlyList<MonthlyInput> months)
    {
        for (var i = 0; i < months.Count; i++)
        {
            if (months[i].RnDDays > 0)
            {
                return true;
            }
        }

        return false;
    }
}
