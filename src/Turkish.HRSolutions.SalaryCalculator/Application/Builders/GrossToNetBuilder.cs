using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Builders;

/// <summary>
/// Calculates the net salary and the employer cost of a gross salary.
/// </summary>
public sealed class GrossToNetBuilder : SalaryCalculationBuilder<GrossToNetBuilder>
{
    internal GrossToNetBuilder(ISalaryCalculator calculator)
        : base(calculator, CalculationMode.GrossToNet)
    {
    }
}
