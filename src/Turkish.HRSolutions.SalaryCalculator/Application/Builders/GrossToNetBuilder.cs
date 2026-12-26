namespace Turkish.HRSolutions.SalaryCalculator;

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
