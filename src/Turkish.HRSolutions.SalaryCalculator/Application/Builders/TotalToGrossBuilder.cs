using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Builders;

/// <summary>
/// Finds the gross salary that costs the employer a given total amount.
/// </summary>
public sealed class TotalToGrossBuilder : SalaryCalculationBuilder<TotalToGrossBuilder>
{
    internal TotalToGrossBuilder(ISalaryCalculator calculator)
        : base(calculator, CalculationMode.TotalToGross)
    {
    }
}
