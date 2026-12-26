using System.Diagnostics.Contracts;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// The fluent entry points of <see cref="ISalaryCalculator"/>. A request record does the same without them.
/// </summary>
/// <example>
/// <code>
/// var calculator = SalaryCalculatorBuilder.Create();
/// var result = calculator.UseGrossToNet().ForYear(2026).Calculate(60_000m);
/// </code>
/// </example>
public static class SalaryCalculatorExtensions
{
    /// <summary>
    /// Starts a calculation from the gross salary to the net salary and the employer cost.
    /// </summary>
    /// <param name="calculator">The calculator that answers.</param>
    [Pure]
    public static YearStep<GrossToNet> UseGrossToNet(this ISalaryCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(calculator);

        return new YearStep<GrossToNet>(calculator, CalculationMode.GrossToNet);
    }

    /// <summary>
    /// Starts a search for the gross salary that gives a desired net salary.
    /// </summary>
    /// <param name="calculator">The calculator that answers.</param>
    [Pure]
    public static YearStep<NetToGross> UseNetToGross(this ISalaryCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(calculator);

        return new YearStep<NetToGross>(calculator, CalculationMode.NetToGross);
    }

    /// <summary>
    /// Starts a search for the gross salary that costs the employer a given total amount.
    /// </summary>
    /// <param name="calculator">The calculator that answers.</param>
    [Pure]
    public static YearStep<TotalToGross> UseTotalToGross(this ISalaryCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(calculator);

        return new YearStep<TotalToGross>(calculator, CalculationMode.TotalToGross);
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
