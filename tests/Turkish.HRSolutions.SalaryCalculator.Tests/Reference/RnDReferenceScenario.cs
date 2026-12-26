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

    private const int InputColumns = 4;

    public static IEnumerable<Func<RnDReferenceScenario>> All() => ReferenceFile
        .ReadScenarios("rnd-references.tsv", InputColumns)
        .Select(static group => Create(group.Key, [.. group]))
        .Select<RnDReferenceScenario, Func<RnDReferenceScenario>>(static scenario => () => scenario);

    /// <inheritdoc />
    public IEnumerable<string> Differences(Result<YearlySalarySnapshot> answer) => ReferenceFile.Differences(answer, Months, Differences);

    /// <inheritdoc />
    public override string ToString() => Name;

    private static IEnumerable<string> Differences(ReferenceMonth expected, MonthlyBreakdown actual)
    {
        // The site leaves the stamp tax incentive with the employer, the library pays it to the employee: the same tax, another pocket.
        var stampTaxIncentive = actual.EmployerStampTaxExemption;

        (string Name, decimal Actual, decimal Tolerance)[] fields =
        [
            ("income tax", actual.EmployeeIncomeTax, Tolerance),
            ("minimum wage exemption", actual.EmployeeIncomeTaxExemptionAmount, Tolerance),
            ("income tax incentive", actual.EmployerIncomeTaxExemptionAmount, Tolerance),
            ("payable income tax", actual.EmployerFinalIncomeTax, Tolerance),
            ("stamp tax incentive", stampTaxIncentive, Tolerance),
            ("payable stamp tax", actual.EmployerStampTax, Tolerance),
            ("employer SGK", actual.EmployerFinalSgkDeduction, Tolerance),
            ("employer unemployment", actual.EmployerFinalUnemploymentInsuranceDeduction, Tolerance),
            ("total cost", actual.EmployerTotalCost - stampTaxIncentive, Tolerance),
            ("net", actual.NetSalary - stampTaxIncentive, Tolerance),
        ];

        return ReferenceFile.Differences(expected, fields);
    }

    private static RnDReferenceScenario Create(string name, IReadOnlyList<string[]> rows)
    {
        var row = rows[0];
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2026,
            MonthlyInput.Uniform(ReferenceFile.Amount(row[0]), workedDays: 30, rndDays: ReferenceFile.Integer(row[1])),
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

        return new RnDReferenceScenario(name, request, [.. rows.Select(static month => ReferenceFile.ReadMonth(month, InputColumns))]);
    }
}
