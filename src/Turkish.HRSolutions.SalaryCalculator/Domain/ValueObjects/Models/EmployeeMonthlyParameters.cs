using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;

internal sealed record EmployeeMonthlyParameters(
    YearParameter YearParameter,
    MonthlySalary MonthlySalary,
    EmployeeTypeConstant EmployeeTypeConstant,
    EmployeeTypeConstant StandardEmployeeTypeConstant,
    CalculationConstant CalculationConstants,
    decimal EmployeeEducationExemptionRate,
    decimal AgiRate,
    int DisabilityDegree,
    bool IsPensioner = false);
