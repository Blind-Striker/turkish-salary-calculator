using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// Where the bytes of a parameter file come from.
/// </summary>
internal interface IParameterSource
{
    /// <summary>The name for error messages.</summary>
    public string Name { get; }

    public Result<byte[]> Read();
}
