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
        [2017] = 1_404.06m,
        [2018] = 1_603.12m,
        [2019] = 2_020.90m,
        [2020] = 2_324.70m,
        [2021] = 2_825.90m,
    };

    private const int InputColumns = 9;

    /// <summary>
    /// Reads the results that were taken from verginet.net, muhasebenews.com, hesaplama.net, brutmaas.net and agsoft.com.tr
    /// on 2026-12-26.
    /// Verginet's 2017 results are left out, except at the minimum wage: they cap the SGK base there instead of at 7.5 times it.
    /// brutmaas.net and agsoft.com.tr have rows only up to 2021: from 2022 on they show the taxes after the exemption and not before it.
    /// Left out too: months whose unrounded tax base ends exactly on a bracket limit, because it reports no income tax for them.
    /// </summary>
    public static IEnumerable<Func<ReferenceScenario>> All() => ReferenceFile
        .ReadScenarios("calculator-references.tsv", InputColumns)
        .Select(static group => Create(group.Key, [.. group]))
        .Select<ReferenceScenario, Func<ReferenceScenario>>(static scenario => () => scenario);

    /// <inheritdoc />
    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer) => ReferenceFile.Differences(answer, Months.Select(WithAdditionalAgi), Differences);

    /// <inheritdoc />
    public override string ToString() => Name;

    /// <summary>
    /// Verginet leaves out the additional AGI. In these years it makes up the net wage of a full month to the net minimum
    /// wage (Income Tax Communiqués 294, 299 and 303); <see cref="LawExamples"/> has the examples of the law.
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
        (string Name, decimal Actual, decimal Tolerance)[] fields =
        [
            ("gross", actual.CalculatedGrossSalary, MonthlyTolerance),
            ("employee SGK", actual.EmployeeSgkDeduction, MonthlyTolerance),
            ("employee unemployment", actual.EmployeeUnemploymentInsuranceDeduction, MonthlyTolerance),
            ("income tax", actual.EmployeeIncomeTax, MonthlyTolerance),
            ("stamp tax", actual.StampTax, MonthlyTolerance),
            ("cumulative tax base", actual.CumulativeIncomeTaxBase, CumulativeTolerance),
            ("AGI", actual.AgiAmount, MonthlyTolerance),
            ("income tax exemption", actual.EmployeeIncomeTaxExemptionAmount, MonthlyTolerance),
            ("stamp tax exemption", actual.EmployeeStampTaxExemption, MonthlyTolerance),
            ("final net", actual.FinalNetSalary, MonthlyTolerance),
            ("employer SGK", actual.EmployerFinalSgkDeduction, MonthlyTolerance),
            ("employer unemployment", actual.EmployerFinalUnemploymentInsuranceDeduction, MonthlyTolerance),
            ("total cost", actual.EmployerTotalCost, MonthlyTolerance),
        ];

        return ReferenceFile.Differences(expected, fields);
    }

    private static ReferenceScenario Create(string name, IReadOnlyList<string[]> rows)
    {
        var row = rows[0];
        var year = ReferenceFile.Integer(row[1]);
        var disability = ReferenceFile.Integer(row[8]);

        var request = new SalaryCalculationRequest(
            row[2] is "netToGross" ? CalculationMode.NetToGross : CalculationMode.GrossToNet,
            year,
            Wages(row[3]),
            Disability: disability == 0 ? DisabilityDegreeId.None : DisabilityDegreeId.FromDegree(disability),
            IsPensioner: row[7] is "yes",
            EmployerDiscount: Sector(row[4]),
            Agi: year < 2022 ? new AgiSettings(Spouse(row[5]), ReferenceFile.Integer(row[6])) : null);

        return new ReferenceScenario(name, request, [.. rows.Select(static month => ReferenceFile.ReadMonth(month, InputColumns))]);
    }

    /// <summary>
    /// Reads "50000" as twelve equal months and "1:40000,7:75000.5" as a wage from January and another one from July.
    /// A month with a wage of 0 is a month without work.
    /// </summary>
    private static IReadOnlyList<MonthlyInput> Wages(string value) => !value.Contains(':', StringComparison.Ordinal)
        ? MonthlyInput.Uniform(ReferenceFile.Amount(value))
        : MonthlyInput.FillForward([.. value.Split(',').Select(FromMonth)]).Value;

    private static (MonthsOfYear Month, decimal Salary, int WorkedDays, int RnDDays) FromMonth(string entry)
    {
        if (entry.Split(':') is not [var month, var amount])
        {
            throw new FormatException($"'{entry}' is not a month and a wage such as 7:75000.5.");
        }

        var wage = ReferenceFile.Amount(amount);

        return (MonthsOfYear.AllMonths[ReferenceFile.Integer(month) - 1], wage, wage == 0m ? 0 : 30, 0);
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
}
