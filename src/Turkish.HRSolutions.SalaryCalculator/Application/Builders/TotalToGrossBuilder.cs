namespace Turkish.HRSolutions.SalaryCalculator;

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
