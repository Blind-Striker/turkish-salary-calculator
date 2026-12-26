using System.Globalization;
using System.IO.Abstractions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// A 2026 payroll of an R&amp;D employee from the calculator of focusarge.com, taken on 2026-12-26: laws 4691 and 5746, every
/// education, full and partial R&amp;D months, and wages on both sides of the R&amp;D wage cap.
/// Months with some R&amp;D days above the cap are left out: that calculator applies the cap to the whole wage, this library to
/// the R&amp;D part (docs/architecture/calculation.md, "The R&amp;D wage cap").
/// </summary>
public sealed record RnDReferenceScenario(string Name, SalaryCalculationRequest Request, IReadOnlyList<ReferenceMonth> Months) : IWitness
{
    private const decimal Tolerance = 0.02m;

    private static readonly FileSystem FileSystem = new();

    public static IEnumerable<Func<RnDReferenceScenario>> All()
    {
        var path = FileSystem.Path.Combine(AppContext.BaseDirectory, "Reference", "rnd-references.tsv");

        return FileSystem.File
            .ReadLines(path)
            .Skip(1)
            .Select(line => line.Split('\t'))
            .GroupBy(row => string.Join(' ', row[..4]), StringComparer.Ordinal)
            .Select(group => Create(group.Key, [.. group]))
            .Select<RnDReferenceScenario, Func<RnDReferenceScenario>>(scenario => () => scenario);
    }

    /// <inheritdoc />
    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer)
    {
        ArgumentNullException.ThrowIfNull(answer);

        return answer.IsFailure ? ["refused: " + string.Join("; ", answer.Errors.Select(error => error.Message))] : Months.SelectMany(month => Differences(month, answer.Value.MonthlyBreakdowns[month.Month - 1]));
    }

    /// <inheritdoc />
    public override string ToString() => Name;

    private static IEnumerable<string> Differences(ReferenceMonth expected, MonthlyBreakdown actual)
    {
        // The site leaves the stamp tax incentive with the employer, the library pays it to the employee: the same tax, another pocket.
        var stampTaxIncentive = actual.EmployerStampTaxExemption;

        (string Name, decimal Actual)[] fields =
        [
            ("income tax", actual.EmployeeIncomeTax),
            ("minimum wage exemption", actual.EmployeeIncomeTaxExemptionAmount),
            ("income tax incentive", actual.EmployerIncomeTaxExemptionAmount),
            ("payable income tax", actual.EmployerFinalIncomeTax),
            ("stamp tax incentive", stampTaxIncentive),
            ("payable stamp tax", actual.EmployerStampTax),
            ("employer SGK", actual.EmployerFinalSgkDeduction),
            ("employer unemployment", actual.EmployerFinalUnemploymentInsuranceDeduction),
            ("total cost", actual.EmployerTotalCost - stampTaxIncentive),
            ("net", actual.NetSalary - stampTaxIncentive),
        ];

        return fields
            .Select((field, column) => (field.Name, field.Actual, Expected: expected.Amounts[column]))
            .Where(field => Math.Abs(field.Actual - field.Expected) > Tolerance)
            .Select(field => string.Create(CultureInfo.InvariantCulture, $"month {expected.Month} {field.Name}: expected {field.Expected}, actual {field.Actual:F2}"));
    }

    private static RnDReferenceScenario Create(string name, IReadOnlyList<string[]> rows)
    {
        var row = rows[0];
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2026,
            MonthlyInput.Uniform(Amount(row[0]), workedDays: 30, rndDays: int.Parse(row[1], CultureInfo.InvariantCulture)),
            row[2] is "technopark" ? EmployeeTypeId.Teknokent4691 : EmployeeTypeId.RnD5746,
            EmployerDiscount: row[3] switch
            {
                "manufacturing" => EmployerSector.Manufacturing,
                "other" => EmployerSector.Other,
                _ => null,
            },
            RnD: row[2] switch
            {
                "research95" => RnDSettings.DoctorateOrFundamentalSciencesMasters(),
                "research90" => RnDSettings.MastersOrFundamentalSciencesBachelors(),
                "research80" => RnDSettings.Other(),
                _ => null,
            });

        return new RnDReferenceScenario(name, request, [.. rows.Select(month => new ReferenceMonth(int.Parse(month[4], CultureInfo.InvariantCulture), [.. month[5..].Select(Amount)]))]);
    }

    private static decimal Amount(string value) => decimal.Parse(value, CultureInfo.InvariantCulture);
}
