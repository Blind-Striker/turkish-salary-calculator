using System.Diagnostics.Contracts;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// The fluent entry points of <see cref="ISalaryCalculator"/>. A request record does the same without them.
/// </summary>
/// <example>
/// <code>
/// var calculator = SalaryCalculatorBuilder.Create();
/// var result = calculator.UseGrossToNet.ForYear(2026).Calculate(60_000m);
/// </code>
/// </example>
public static class SalaryCalculatorExtensions
{
    /// <summary>
    /// Provides the entry points for <see cref="ISalaryCalculator"/>.
    /// </summary>
    extension(ISalaryCalculator calculator)
    {
        /// <summary>
        /// Starts a calculation from the gross salary to the net salary and the employer cost.
        /// </summary>
        public YearStep<GrossToNet> UseGrossToNet => new(calculator, CalculationMode.GrossToNet);

        /// <summary>
        /// Starts a search for the gross salary that gives a desired net salary.
        /// </summary>
        public YearStep<NetToGross> UseNetToGross => new(calculator, CalculationMode.NetToGross);

        /// <summary>
        /// Starts a search for the gross salary that costs the employer a given total amount.
        /// </summary>
        public YearStep<TotalToGross> UseTotalToGross => new(calculator, CalculationMode.TotalToGross);
    }

    /// <summary>
    /// Provides the setting that only a search from net to gross has.
    /// </summary>
    extension(Calculation<NetToGross> calculation)
    {
        /// <summary>Sets whether the desired net salary contains the minimum living allowance (AGI). It has an effect until the end of 2021. Default: no.</summary>
        /// <param name="include">Whether the desired net salary contains the allowance.</param>
        [Pure]
        public Calculation<NetToGross> WithAgiIncludedInNet(bool include = true)
            => calculation with { Settings = calculation.Settings with { IsAgiIncludedInNet = include } };
    }
}
