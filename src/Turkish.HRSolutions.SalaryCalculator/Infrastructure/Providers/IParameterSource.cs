using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

/// <summary>
/// Where the text of a parameter file comes from.
/// </summary>
internal interface IParameterSource
{
    /// <summary>The name for error messages.</summary>
    public string Name { get; }

    public Result<string> ReadText();
}
