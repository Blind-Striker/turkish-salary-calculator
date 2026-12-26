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

    private static readonly Func<MonthlyBreakdown, decimal>[] MonthAmounts = AmountsOf<MonthlyBreakdown>();
    private static readonly Func<YearlySalarySnapshot, decimal>[] YearAmounts = AmountsOf<YearlySalarySnapshot>();

    public static IReadOnlyList<AmountGroup> CalculateAll() =>
    [
        .. SalaryParameters.Embedded.AvailableYears
            .SelectMany(EveryCombinationTests.Requests)
            .SelectMany(InEveryDirection)
            .GroupBy(static request => string.Create(CultureInfo.InvariantCulture, $"{request.Year}\t{request.EmployeeType.Value}\t{request.Mode}"), StringComparer.Ordinal)
            .AsParallel()
            .AsOrdered()
            .Select(static group => Calculate(group.Key, [.. group])),
    ];

    /// <summary>All three directions, the AGI inside the net wage too, and a year with a month without work.</summary>
    private static IEnumerable<SalaryCalculationRequest> InEveryDirection(SalaryCalculationRequest request)
    {
        yield return request;
        yield return request with { Months = [.. request.Months.Select(static month => month.Month == MonthsOfYear.June ? new MonthlyInput(month.Month, 0m, 0) : month)] };
        yield return request with { Mode = CalculationMode.TotalToGross };
        yield return request with { Mode = CalculationMode.NetToGross };

        if (request.Agi is not null)
        {
            yield return request with { Mode = CalculationMode.NetToGross, IsAgiIncludedInNet = true };
        }
    }

    /// <summary>Every amount of a type, by name, so that a new one is part of the digest without a change here.</summary>
    private static Func<T, decimal>[] AmountsOf<T>() =>
    [
        .. typeof(T).GetProperties()
            .Where(static property => property.PropertyType == typeof(decimal))
            .OrderBy(static property => property.Name, StringComparer.Ordinal)
            .Select(static property => property.GetMethod!.CreateDelegate<Func<T, decimal>>()),
    ];

    private static AmountGroup Calculate(string key, IReadOnlyList<SalaryCalculationRequest> requests)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var net = 0m;
        var cost = 0m;

        foreach (var request in requests)
        {
            var year = Calculator.Calculate(request).Value;
            net += year.FinalNetSalary;
            cost += year.EmployerTotalCost;
            Append(YearAmounts.Select(amount => amount(year)));

            foreach (var month in year.MonthlyBreakdowns)
            {
                Append(MonthAmounts.Select(amount => amount(month)));
                Append(month.AppliedTaxSlices.Select(static bracket => bracket.Rate));
            }
        }

        return new AmountGroup(key, requests.Count, Text(net), Text(cost), Convert.ToHexStringLower(hash.GetHashAndReset().AsSpan(0, 8)));

        void Append(IEnumerable<decimal> amounts) => hash.AppendData(Encoding.UTF8.GetBytes(string.Join(' ', amounts.Select(Text)) + "\n"));
    }

    private static string Text(decimal amount) => amount.ToString(FourDecimals, CultureInfo.InvariantCulture);
}
