using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// A calculation whose right answer comes from the law or from somebody else's calculator, never from this library.
/// </summary>
public interface IWitness
{
    public SalaryCalculationRequest Request { get; }

    /// <summary>What the library answers differently, or nothing.</summary>
    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer);
}
