using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Builders;

/// <summary>
/// Finds the gross salary that gives a desired net salary.
/// </summary>
public sealed class NetToGrossBuilder : SalaryCalculationBuilder<NetToGrossBuilder>
{
    internal NetToGrossBuilder(ISalaryCalculator calculator)
        : base(calculator, CalculationMode.NetToGross)
    {
    }

    /// <summary>Sets whether the desired net salary contains the minimum living allowance (AGI). It has an effect until the end of 2021. Default: no.</summary>
    /// <param name="include">Whether the desired net salary contains the allowance.</param>
    public NetToGrossBuilder WithAgiIncludedInNet(bool include = true)
    {
        IsAgiIncludedInNet = include;
        return this;
    }
}
