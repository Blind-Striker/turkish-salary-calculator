using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Regression;

/// <summary>
/// What many payrolls of one year, employee type and direction add up to, with a digest of every amount in them. It is our own
/// output: it shows that an amount moved, never that it is right.
/// </summary>
internal sealed record AmountGroup(string Key, int Payrolls, string FinalNet, string TotalCost, string Digest)
{
    /// <summary>A difference in the last digits of a decimal comes from the order of a sum and is no other amount.</summary>
    private const string FourDecimals = "F4";

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    /// <summary>Every amount of a month, by name, so that a new one is part of the digest without a change here.</summary>
    private static readonly Func<MonthlyBreakdown, decimal>[] Amounts =
    [
        .. typeof(MonthlyBreakdown).GetProperties()
            .Where(static property => property.PropertyType == typeof(decimal))
            .OrderBy(static property => property.Name, StringComparer.Ordinal)
            .Select(static property => property.GetMethod!.CreateDelegate<Func<MonthlyBreakdown, decimal>>()),
    ];

    public static IReadOnlyList<AmountGroup> CalculateAll() =>
    [
        .. SalaryParameters.Embedded.AvailableYears
            .SelectMany(EveryCombinationTests.Requests)
            .SelectMany(static request => Enum.GetValues<CalculationMode>().Select(mode => InDirection(request, mode)))
            .GroupBy(static request => string.Create(CultureInfo.InvariantCulture, $"{request.Year}\t{request.EmployeeType.Value}\t{request.Mode}"), StringComparer.Ordinal)
            .AsParallel()
            .AsOrdered()
            .Select(static group => Calculate(group.Key, [.. group])),
    ];

    /// <summary>From net to gross, half of the families want the AGI inside the net wage.</summary>
    private static SalaryCalculationRequest InDirection(SalaryCalculationRequest request, CalculationMode mode) => request with
    {
        Mode = mode,
        IsAgiIncludedInNet = mode == CalculationMode.NetToGross && request is { Agi: not null, IsPensioner: false },
    };

    private static AmountGroup Calculate(string key, IReadOnlyList<SalaryCalculationRequest> requests)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var net = 0m;
        var cost = 0m;

        foreach (var request in requests)
        {
            var result = Calculator.Calculate(request);
            if (result.IsFailure)
            {
                hash.AppendData(Encoding.UTF8.GetBytes(string.Join(' ', result.Errors.Select(static error => error.Code))));
                continue;
            }

            net += result.Value.FinalNetSalary;
            cost += result.Value.EmployerTotalCost;

            foreach (var month in result.Value.MonthlyBreakdowns)
            {
                hash.AppendData(Encoding.UTF8.GetBytes(string.Join(' ', Amounts.Select(amount => Text(amount(month))))));
            }
        }

        return new AmountGroup(key, requests.Count, Text(net), Text(cost), Convert.ToHexStringLower(hash.GetHashAndReset().AsSpan(0, 8)));
    }

    private static string Text(decimal amount) => amount.ToString(FourDecimals, CultureInfo.InvariantCulture);
}
