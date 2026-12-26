using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// A payroll that the law does not know, so the library must refuse it instead of inventing an amount.
/// </summary>
public sealed record LawRefusal(string Source, SalaryCalculationRequest Request, ErrorCode Expected) : IWitness
{
    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer)
    {
        ArgumentNullException.ThrowIfNull(answer);

        return answer.IsFailure && answer.Errors.All(error => error.Code == Expected) ? [] : [$"expected only {Expected}"];
    }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Source}: {Request.Year} is refused");
}
