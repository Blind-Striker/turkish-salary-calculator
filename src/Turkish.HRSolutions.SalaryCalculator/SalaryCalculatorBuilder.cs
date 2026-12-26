using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// The way to a calculator without dependency injection.
/// </summary>
public static class SalaryCalculatorBuilder
{
    /// <summary>
    /// Creates a calculator. Create it once and share it: it is thread-safe and keeps nothing between calculations.
    /// </summary>
    /// <param name="parameters">Your own wages, brackets and rates, or null for those that ship with the library.</param>
    /// <example>
    /// <code>
    /// // The parameters of the library
    /// var calculator = SalaryCalculatorBuilder.Create();
    ///
    /// // A year of your own on top of them
    /// var custom = SalaryCalculatorBuilder.Create(SalaryParameters.Embedded.WithYearsFromFile("2027.json"));
    /// </code>
    /// </example>
    public static ISalaryCalculator Create(SalaryParameters? parameters = null) => new SalaryCalculatorService(parameters ?? SalaryParameters.Embedded);
}
