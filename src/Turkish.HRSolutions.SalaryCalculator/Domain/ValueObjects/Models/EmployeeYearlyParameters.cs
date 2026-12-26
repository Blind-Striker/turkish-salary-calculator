using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;

internal sealed record EmployeeYearlyParameters(
    YearParameter YearParameter,
    IEnumerable<MonthlySalary> MonthlySalaries,
    EmployeeTypeConstant EmployeeTypeConstant,
    EmployeeTypeConstant StandardEmployeeTypeConstant,
    CalculationConstant CalculationConstants,
    decimal EmployeeEducationExemptionRate,
    decimal AgiRate,
    int DisabilityDegree,
    bool IsPensioner = false);
