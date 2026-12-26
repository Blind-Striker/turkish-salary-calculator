using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// Every year with every employee type, pensioner, disability, family, days and wage level. Nobody can write the right amount
/// of each combination down, so this checks what is true for every payroll. The amounts themselves have witnesses.
/// </summary>
public sealed class EveryCombinationTests
{
    private const decimal Kurus = 0.01m;

    /// <summary>A sum in another order can differ in the last digits of a decimal.</summary>
    private const decimal LastDigits = 0.000001m;

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    /// <summary>What the first months pay, as a multiple of the later wage. After high wages even the minimum wage is in a high bracket.</summary>
    private static readonly decimal[] EarlierWages = [1m, 14m];

    private static readonly bool[] YesAndNo = [false, true];

    private static readonly (int Worked, int RnD)[] RnDDays = [(30, 30), (30, 11), (17, 5)];

    private static readonly (int Worked, int RnD)[] OrdinaryDays = [(30, 0), (17, 0)];

    public static IEnumerable<int> Years() => SalaryParameters.Embedded.AvailableYears;

    [Test]
    [MethodDataSource(nameof(Years))]
    public async Task Calculate_Should_KeepEveryPromise_In(int year)
    {
        var broken = Requests(year)
            .AsParallel()
            .SelectMany(request => BrokenPromises(request).Select(promise => Describe(request) + ": " + promise))
            .Take(20)
            .ToList();

        await Assert.That(broken).IsEmpty();
    }

    /// <summary>
    /// Goes up in small steps through the places where a rule starts or ends: the minimum wage, the SGK ceiling, the brackets
    /// and the R&amp;D wage cap.
    /// </summary>
    [Test]
    [MethodDataSource(nameof(Years))]
    public async Task Calculate_Should_NeverPayLess_When_TheWageIsHigher_In(int year)
    {
        var parameter = SalaryParameters.Embedded.FindYear(year)!;
        var minimum = parameter.MinGrossWages.Max(static wage => wage.Amount);
        decimal[] places =
        [
            .. parameter.MinGrossWages.SelectMany(static wage => new[] { wage.Amount, wage.SgkCeil }),
            .. parameter.TaxSlices.Where(static bracket => bracket.Ceil is not null).Select(static bracket => bracket.Ceil!.Value / 12m / 0.85m),
            minimum * 40m,
        ];
        var wages = places
            .SelectMany(static place => Enumerable.Range(-10, 31).Select(step => place * (1m + (step / 200m))))
            .Where(wage => wage >= minimum)
            .Order()
            .ToList();

        var lower = SalaryParameters.Embedded.Constants.EmployeeTypes
            .Where(type => type.ExistsInYear(year))
            .AsParallel()
            .SelectMany(type => wages.Zip(wages.Skip(1)).Where(pair => PaysLess(type, year, pair.First, pair.Second)).Select(pair => string.Create(CultureInfo.InvariantCulture, $"type {type.Id}: {pair.Second} pays or costs less than {pair.First}")))
            .Take(20)
            .ToList();

        await Assert.That(lower).IsEmpty();
    }

    private static bool PaysLess(EmployeeTypeConstant type, int year, decimal lowerWage, decimal higherWage)
    {
        var lower = Calculate(lowerWage);
        var higher = Calculate(higherWage);

        return higher.FinalNetSalary < lower.FinalNetSalary - Kurus || higher.EmployerTotalCost < lower.EmployerTotalCost - Kurus;

        YearlySalarySnapshot Calculate(decimal gross) => Calculator.Calculate(new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            year,
            Months(type, year, gross, workedDays: 30, type.ResearchAndDevelopmentTaxExemption ? 20 : 0),
            EmployeeTypeId.FromId(type.Id),
            Agi: AgiSettings.Unmarried())).Value;
    }

    /// <summary>The payrolls of a year, from gross to net.</summary>
    internal static IEnumerable<SalaryCalculationRequest> Requests(int year)
    {
        var parameter = SalaryParameters.Embedded.FindYear(year)!;
        var minimum = parameter.MinGrossWages.Max(static wage => wage.Amount);
        AgiSettings?[] families = parameter.MinWageEmployeeTaxExemption
            ? [null]
            : [null, AgiSettings.Unmarried(), AgiSettings.MarriedSpouseNotWorking(3)];

        return from type in SalaryParameters.Embedded.Constants.EmployeeTypes
               where type.ExistsInYear(year)
               from days in type.ResearchAndDevelopmentTaxExemption ? RnDDays : OrdinaryDays
               from earlierWage in EarlierWages
               from gross in new[] { minimum, minimum * 1.05m, minimum * 4m, minimum * 12m, minimum * 60m }
               from degree in new[] { DisabilityDegreeId.None, DisabilityDegreeId.First }
               from isPensioner in YesAndNo
               from family in families
               select new SalaryCalculationRequest(
                   CalculationMode.GrossToNet,
                   year,
                   Months(type, year, gross, days.Worked, days.RnD, earlierWage),
                   EmployeeTypeId.FromId(type.Id),
                   degree,
                   isPensioner,
                   EmployerDiscount: EmployerSector.Manufacturing,
                   Agi: family);
    }

    /// <summary>A raise or a cut in May, a cut in October, and no work in the months in which the type does not exist.</summary>
    private static MonthlyInput[] Months(EmployeeTypeConstant type, int year, decimal gross, int workedDays, int rndDays, decimal earlierWage = 1m)
        =>
        [
            .. MonthsOfYear.AllMonths.Select(month =>
            {
                if (!type.ExistsIn(PayrollMonth.From(year, month.Number)))
                {
                    return new MonthlyInput(month, 0m, 0);
                }

                var factor = month.Number switch
                {
                    < 5 => earlierWage,
                    < 10 => 1.1m,
                    _ => 1m,
                };

                return new MonthlyInput(month, gross * factor, workedDays, rndDays);
            }),
        ];

    private static IEnumerable<string> BrokenPromises(SalaryCalculationRequest request)
    {
        var result = Calculator.Calculate(request);
        if (result.IsFailure)
        {
            return ["refused: " + string.Join("; ", result.Errors.Select(static error => error.Message))];
        }

        return result.Value.MonthlyBreakdowns
            .SelectMany(month => BrokenPromises(request, month))
            .Concat(BrokenTotals(result.Value))
            .Concat(BrokenWayBack(request, result.Value));
    }

    private static IEnumerable<string> BrokenPromises(SalaryCalculationRequest request, MonthlyBreakdown month)
    {
        decimal[] amounts =
        [
            month.NetSalary,
            month.AgiAmount,
            month.IncomeTaxBase,
            month.EmployeeFinalSgkDeduction,
            month.EmployeeFinalUnemploymentInsuranceDeduction,
            month.EmployeeIncomeTax - month.EmployeeIncomeTaxExemptionAmount,
            month.StampTax - month.TotalStampTaxExemption,
            month.EmployerFinalSgkDeduction,
            month.EmployerFinalUnemploymentInsuranceDeduction,
            month.EmployerIncomeTaxExemptionAmount,
            month.EmployerFinalIncomeTax,
            month.EmployerStampTax,
        ];

        for (var i = 0; i < amounts.Length; i++)
        {
            if (amounts[i] < 0m)
            {
                yield return string.Create(CultureInfo.InvariantCulture, $"month {month.Month.Number}: amount {i} is negative ({amounts[i]:F2})");
            }
        }

        // What the employer pays goes to the employee or to the state, and the state gives up exactly the exemptions.
        var stampTaxKeptByEmployer = request.Year < 2022 ? month.EmployerStampTaxExemption : 0m;
        var cost = month.CalculatedGrossSalary
                   + month.EmployerSgkDeduction
                   + month.EmployerUnemploymentInsuranceDeduction
                   - month.TotalSgkExemption
                   - month.EmployerIncomeTaxExemptionAmount
                   - stampTaxKeptByEmployer;
        if (Math.Abs(cost - month.EmployerTotalCost) > Kurus)
        {
            yield return string.Create(CultureInfo.InvariantCulture, $"month {month.Month.Number}: {month.EmployerTotalCost - cost:F2} TRY come from nowhere");
        }
    }

    private static IEnumerable<string> BrokenTotals(YearlySalarySnapshot year)
    {
        (string Name, decimal Total, decimal Sum)[] totals =
        [
            ("net", year.FinalNetSalary, year.MonthlyBreakdowns.Sum(static month => month.FinalNetSalary)),
            ("cost", year.EmployerTotalCost, year.MonthlyBreakdowns.Sum(static month => month.EmployerTotalCost)),
            ("half years", year.EmployerTotalCost, year.FirstHalfEmployerTotalCost + year.SecondHalfEmployerTotalCost),
            ("worked days", year.TotalWorkDays, year.FirstHalfWorkedDays + year.SecondHalfWorkedDays),
        ];

        return totals.Where(static total => Math.Abs(total.Total - total.Sum) > LastDigits).Select(static total => "the total of " + total.Name + " is not the sum of the months");
    }

    /// <summary>From the net wage and from the total cost back to the gross wage.</summary>
    private static IEnumerable<string> BrokenWayBack(SalaryCalculationRequest request, YearlySalarySnapshot year)
    {
        // The entered net is for a full month, the entered cost for the worked days.
        var fromNet = Back(CalculationMode.NetToGross, static (month, input) => month.NetSalary * 30m / input.WorkedDays);
        var fromCost = Back(CalculationMode.TotalToGross, static (month, _) => month.EmployerTotalCost);

        return Compare("net", fromNet).Concat(Compare("cost", fromCost)).Concat(request.Agi is null ? [] : BrokenWish());

        // AGI makes several gross wages pay the same, so the way back is right when it pays the wish with no higher wage.
        IEnumerable<string> BrokenWish()
        {
            var paid = Back(CalculationMode.NetToGross, static (month, input) => month.FinalNetSalary * 30m / input.WorkedDays, isAgiIncluded: true).Value;

            return year.MonthlyBreakdowns
                .Zip(paid.MonthlyBreakdowns)
                .Where(static pair => Math.Abs(pair.First.FinalNetSalary - pair.Second.FinalNetSalary) > Kurus
                                      || pair.Second.CalculatedGrossSalary > pair.First.CalculatedGrossSalary + Kurus)
                .Select(pair => string.Create(
                    CultureInfo.InvariantCulture,
                    $"month {pair.First.Month.Number}: {pair.Second.CalculatedGrossSalary:F2} pays {pair.Second.FinalNetSalary:F2} instead of {pair.First.FinalNetSalary:F2}"));
        }

        Result<YearlySalarySnapshot> Back(CalculationMode mode, Func<MonthlyBreakdown, MonthlyInput, decimal> amount, bool isAgiIncluded = false) => Calculator.Calculate(request with
        {
            Mode = mode,
            IsAgiIncludedInNet = isAgiIncluded,
            Months =
            [
                .. request.Months.Select((input, i) => input.WorkedDays == 0
                    ? input
                    : new MonthlyInput(input.Month, amount(year.MonthlyBreakdowns[i], input), input.WorkedDays, input.RnDDays)),
            ],
        });

        IEnumerable<string> Compare(string from, Result<YearlySalarySnapshot> back)
        {
            if (back.IsFailure)
            {
                return ["no way back from " + from];
            }

            return year.MonthlyBreakdowns
                .Zip(back.Value.MonthlyBreakdowns)
                .Where(static pair => Math.Abs(pair.First.CalculatedGrossSalary - pair.Second.CalculatedGrossSalary) > Kurus)
                .Select(pair => string.Create(
                    CultureInfo.InvariantCulture,
                    $"month {pair.First.Month.Number}: from {from} the gross is {pair.Second.CalculatedGrossSalary:F2} instead of {pair.First.CalculatedGrossSalary:F2}"));
        }
    }

    private static string Describe(SalaryCalculationRequest request) => string.Create(
        CultureInfo.InvariantCulture,
        $"{request.Year} type {request.EmployeeType.Value} gross {request.Months[^1].Salary} days {request.Months[^1].WorkedDays}/{request.Months[^1].RnDDays} disability {request.Disability.Value} pensioner {request.IsPensioner} children {request.Agi?.NumberOfChildren}");
}
