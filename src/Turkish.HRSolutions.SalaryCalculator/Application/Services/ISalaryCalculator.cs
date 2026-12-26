using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Services;

/// <summary>
/// Primary interface for the Turkish Salary Calculator service.
/// Validates requests and performs salary calculations.
/// </summary>
/// <remarks>
/// <para>
/// Use via DI (<c>services.AddSalaryCalculator()</c>) or standalone
/// (<c>SalaryCalculatorBuilder.Create()</c>).
/// </para>
/// <para>
/// All methods return <see cref="Result{T}"/> instead of throwing exceptions
/// for expected validation failures.
/// </para>
/// <para>
/// A calculator is immutable and safe to share between threads.
/// </para>
/// </remarks>
public interface ISalaryCalculator
{
    /// <summary>
    /// The wages, brackets and rates that this calculator uses, for example to list the years or to show a bracket.
    /// </summary>
    public SalaryParameters Parameters { get; }

    /// <summary>
    /// Calculates salary using the unified request type.
    /// </summary>
    /// <remarks>
    /// <para>
    /// This is the primary calculation method that supports all calculation modes
    /// through a single entry point. The calculation mode is determined by the
    /// <see cref="SalaryCalculationRequest.Mode"/> property.
    /// </para>
    /// <para>
    /// Use the fluent builders (<see cref="Builders.GrossToNetBuilder"/>, etc.)
    /// for a more guided API experience, or construct <see cref="SalaryCalculationRequest"/>
    /// directly for full control.
    /// </para>
    /// </remarks>
    /// <param name="request">The unified salary calculation request.</param>
    /// <returns>A result containing the yearly salary snapshot, or errors if validation fails.</returns>
    public Result<YearlySalarySnapshot> Calculate(SalaryCalculationRequest request);
}
