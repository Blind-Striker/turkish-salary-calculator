using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// The outcome of the check of a request, with the parameters that the check found on its way. A success has both.
/// </summary>
/// <param name="Result">The errors or the warnings.</param>
/// <param name="Year">The parameters of the year, or null when nobody knows it.</param>
/// <param name="EmployeeType">The employee type, or null when nobody knows it.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct ValidatedRequest(Result Result, YearParameter? Year, EmployeeTypeConstant? EmployeeType);
