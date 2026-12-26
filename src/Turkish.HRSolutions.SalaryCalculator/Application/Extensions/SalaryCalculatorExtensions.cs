using Turkish.HRSolutions.SalaryCalculator.Application.Builders;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Extensions;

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
    /// Provides fluent builder access for <see cref="ISalaryCalculator"/>.
    /// </summary>
    extension(ISalaryCalculator calculator)
    {
        /// <summary>
        /// Starts a calculation from the gross salary to the net salary and the employer cost.
        /// </summary>
        public GrossToNetBuilder UseGrossToNet => new(calculator);

        /// <summary>
        /// Starts a search for the gross salary that gives a desired net salary.
        /// </summary>
        public NetToGrossBuilder UseNetToGross => new(calculator);

        /// <summary>
        /// Starts a search for the gross salary that costs the employer a given total amount.
        /// </summary>
        public TotalToGrossBuilder UseTotalToGross => new(calculator);
    }
}
