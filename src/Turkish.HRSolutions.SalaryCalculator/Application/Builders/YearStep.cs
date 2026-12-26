using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Application.Builders;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// The start of a calculation. It knows the direction and asks for the year, without which there is no minimum wage and no tax
/// bracket.
/// </summary>
/// <typeparam name="TDirection"><see cref="GrossToNet"/>, <see cref="NetToGross"/> or <see cref="TotalToGross"/>.</typeparam>
[StructLayout(LayoutKind.Auto)]
public readonly record struct YearStep<TDirection>
{
    private readonly ISalaryCalculator _calculator;
    private readonly CalculationMode _mode;

    internal YearStep(ISalaryCalculator calculator, CalculationMode mode)
    {
        _calculator = calculator;
        _mode = mode;
    }

    /// <summary>Sets the calendar year, which selects the minimum wage, the tax brackets and the ceilings.</summary>
    /// <param name="year">The calendar year, 2016 or later.</param>
    [Pure]
    public Calculation<TDirection> ForYear(int year) => new(_calculator, new CalculationSettings(_mode, year));
}
