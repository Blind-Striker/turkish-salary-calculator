using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// One amount of one month that a law, a communiqué or an official table states.
/// </summary>
public sealed record LawExample(
    string Source,
    SalaryCalculationRequest Request,
    int Month,
    string Field,
    Func<MonthlyBreakdown, decimal> Actual,
    decimal Expected) : IWitness
{
    /// <summary>The official examples round every step to a kuruş, sometimes up and sometimes down.</summary>
    private const decimal Tolerance = 0.03m;

    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer)
    {
        ArgumentNullException.ThrowIfNull(answer);

        if (answer.IsFailure)
        {
            return ["refused: " + string.Join("; ", answer.Errors.Select(error => error.Message))];
        }

        var amount = Actual(answer.Value.MonthlyBreakdowns[Month - 1]);

        return Math.Abs(amount - Expected) <= Tolerance
            ? []
            : [string.Create(CultureInfo.InvariantCulture, $"month {Month} {Field}: expected {Expected}, actual {amount:F2}")];
    }

    public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Source}: {Request.Year}-{Month:00} {Field}");
}
