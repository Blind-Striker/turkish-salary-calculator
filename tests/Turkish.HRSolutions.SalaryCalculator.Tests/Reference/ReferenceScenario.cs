using System.Globalization;
using System.IO.Abstractions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// One calculation that a public salary calculator made, with its results for some months.
/// </summary>
public sealed record ReferenceScenario(string Name, SalaryCalculationRequest Request, IReadOnlyList<ReferenceMonth> Months)
{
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
    public override string ToString() => Name;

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
