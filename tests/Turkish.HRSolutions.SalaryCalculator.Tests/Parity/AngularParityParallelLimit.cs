using TUnit.Core.Interfaces;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Parallel limiter for Angular parity tests.
/// Limits concurrent CLI calls to avoid overwhelming the system.
/// </summary>
public sealed record AngularParityParallelLimit : IParallelLimit
{
    /// <summary>
    /// Gets the maximum number of concurrent tests.
    /// </summary>
    public int Limit => 8;
}
