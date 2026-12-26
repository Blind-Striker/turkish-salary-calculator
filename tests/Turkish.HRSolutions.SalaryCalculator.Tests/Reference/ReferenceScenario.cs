using System.Globalization;
using System.IO.Abstractions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// One calculation that a public salary calculator made, with its results for some months.
/// </summary>
public sealed record ReferenceScenario(string Name, SalaryCalculationRequest Request, IReadOnlyList<ReferenceMonth> Months) : IWitness
{
    /// <summary>The sites round every amount to a kuruş before they add it up.</summary>
    private const decimal MonthlyTolerance = 0.06m;

    /// <summary>The same rounding, added up over twelve months.</summary>
    private const decimal CumulativeTolerance = 0.6m;

    /// <summary>
    /// The net minimum wages with AGI for an unmarried employee without children, as the Ministry of Labour published them.
    /// </summary>
    private static readonly Dictionary<int, decimal> NetMinimumWages = new()
    {
        [2016] = 1_300.99m,
        [2018] = 1_603.12m,
        [2019] = 2_020.90m,
        [2020] = 2_324.70m,
        [2021] = 2_825.90m,
    };

    private static readonly FileSystem FileSystem = new();

    /// <summary>
    /// Reads the results that were taken from verginet.net and muhasebenews.com on 2026-12-26.
    /// Verginet's 2017 results are left out: they cap the SGK base at the minimum wage instead of 7.5 times it.
    /// </summary>
    public static IEnumerable<Func<ReferenceScenario>> All()
    {
        var path = FileSystem.Path.Combine(AppContext.BaseDirectory, "Reference", "calculator-references.tsv");
        var rows = FileSystem.File.ReadLines(path).Skip(1).Select(line => line.Split('\t'));

        return rows
            .GroupBy(row => string.Join(' ', row[..9]), StringComparer.Ordinal)
            .Select(group => Create(group.Key, [.. group]))
            .Select<ReferenceScenario, Func<ReferenceScenario>>(scenario => () => scenario);
    }

    /// <inheritdoc />
    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer)
    {
        ArgumentNullException.ThrowIfNull(answer);

        return answer.IsFailure ? ["refused: " + string.Join("; ", answer.Errors.Select(error => error.Message))] : Months.Select(WithAdditionalAgi).SelectMany(month => Differences(month, answer.Value.MonthlyBreakdowns[month.Month - 1]));
    }

    /// <inheritdoc />
    public override string ToString() => Name;

    /// <summary>
    /// The sites leave out the additional AGI. In these years it makes up the net wage of a full month to the net minimum
    /// wage (Income Tax Communiqués 294 and 303); <see cref="LawExamples"/> has the examples of the law.
    /// </summary>
    private ReferenceMonth WithAdditionalAgi(ReferenceMonth month)
    {
        const int agi = 6;
        const int finalNet = 9;

        if (!NetMinimumWages.TryGetValue(Request.Year, out var netMinimumWage) || month.Amounts[finalNet] >= netMinimumWage - MonthlyTolerance)
        {
            return month;
        }

        var amounts = month.Amounts.ToArray();
        amounts[agi] += netMinimumWage - amounts[finalNet];
        amounts[finalNet] = netMinimumWage;
        return month with { Amounts = amounts };
    }

    private static IEnumerable<string> Differences(ReferenceMonth expected, MonthlyBreakdown actual)
    {
        (string Name, decimal Actual)[] fields =
        [
            ("gross", actual.CalculatedGrossSalary),
            ("employee SGK", actual.EmployeeSgkDeduction),
            ("employee unemployment", actual.EmployeeUnemploymentInsuranceDeduction),
            ("income tax", actual.EmployeeIncomeTax),
            ("stamp tax", actual.StampTax),
            ("cumulative tax base", actual.CumulativeIncomeTaxBase),
            ("AGI", actual.AgiAmount),
            ("income tax exemption", actual.EmployeeIncomeTaxExemptionAmount),
            ("stamp tax exemption", actual.EmployeeStampTaxExemption),
            ("final net", actual.FinalNetSalary),
            ("employer SGK", actual.EmployerFinalSgkDeduction),
            ("employer unemployment", actual.EmployerFinalUnemploymentInsuranceDeduction),
            ("total cost", actual.EmployerTotalCost),
        ];

        return fields
            .Select((field, column) => (field.Name, field.Actual, Expected: expected.Amounts[column]))
            .Where(field => Math.Abs(field.Actual - field.Expected) > (field.Name is "cumulative tax base" ? CumulativeTolerance : MonthlyTolerance))
            .Select(field => string.Create(CultureInfo.InvariantCulture, $"month {expected.Month} {field.Name}: expected {field.Expected}, actual {field.Actual:F2}"));
    }

    private static ReferenceScenario Create(string name, IReadOnlyList<string[]> rows)
    {
        var row = rows[0];
        var year = Integer(row[1]);
        var disability = Integer(row[8]);

        var request = new SalaryCalculationRequest(
            row[2] is "netToGross" ? CalculationMode.NetToGross : CalculationMode.GrossToNet,
            year,
            MonthlyInput.Uniform(Amount(row[3])),
            Disability: disability == 0 ? DisabilityDegreeId.None : DisabilityDegreeId.FromDegree(disability),
            IsPensioner: row[7] is "yes",
            EmployerDiscount: Sector(row[4]),
            Agi: year < 2022 ? new AgiSettings(Spouse(row[5]), Integer(row[6])) : null);

        return new ReferenceScenario(name, request, [.. rows.Select(month => new ReferenceMonth(Integer(month[9]), [.. month[10..].Select(Amount)]))]);
    }

    private static EmployerSector? Sector(string discount) => discount switch
    {
        "none" => null,
        "manufacturing" => EmployerSector.Manufacturing,
        _ => EmployerSector.Other,
    };

    private static SpouseStatus Spouse(string value) => value switch
    {
        "working" => SpouseStatus.SpouseWorking,
        "notWorking" => SpouseStatus.SpouseNotWorking,
        _ => SpouseStatus.Unmarried,
    };

    private static int Integer(string value) => int.Parse(value, CultureInfo.InvariantCulture);

    private static decimal Amount(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
