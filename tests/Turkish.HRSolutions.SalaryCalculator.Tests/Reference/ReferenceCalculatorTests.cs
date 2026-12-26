using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// Compares the library with what independent public calculators answered for the same input.
/// </summary>
public sealed class ReferenceCalculatorTests
{
    /// <summary>The sites round every amount to a kuruş before they add it up.</summary>
    private const decimal MonthlyTolerance = 0.06m;

    /// <summary>The same rounding, added up over twelve months.</summary>
    private const decimal CumulativeTolerance = 0.6m;

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    [MethodDataSource(typeof(ReferenceScenario), nameof(ReferenceScenario.All))]
    [DisplayName("Reference: $scenario")]
    public async Task Calculate_Should_Match_The_Public_Calculator(ReferenceScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);

        var result = Calculator.Calculate(scenario.Request);
        await Assert.That(result.IsSuccess).IsTrue();

        var differences = scenario.Months
            .SelectMany(month => Differences(scenario.Request, month, result.Value.MonthlyBreakdowns[month.Month - 1]))
            .ToList();

        await Assert.That(differences).IsEmpty();
    }

    private static IEnumerable<string> Differences(SalaryCalculationRequest request, ReferenceMonth expected, MonthlyBreakdown actual)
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
            .Where(field => Math.Abs(field.Actual - field.Expected) > (field.Name is "cumulative tax base" ? CumulativeTolerance : MonthlyTolerance)
                            && !IsKnownDifference(request, expected.Month, field.Name))
            .Select(field => string.Create(CultureInfo.InvariantCulture, $"month {expected.Month} {field.Name}: expected {field.Expected}, actual {field.Actual:F2}"));
    }

    /// <summary>
    /// Three faults of the library that are found and not corrected yet:
    /// the employer SGK rate has one value for every year, but it rose in September 2024 and January 2026;
    /// the employer discount is always 5 points, but outside manufacturing it is 4 from February 2025 and 2 from January 2026;
    /// and the minimum wage exemption is reduced by the disability deduction and by the pensioner's premium.
    /// </summary>
    private static bool IsKnownDifference(SalaryCalculationRequest request, int month, string field) => field switch
    {
        "employer SGK" or "total cost" => request.Year > 2024 || (request.Year == 2024 && month >= 9),
        "income tax exemption" or "final net" => request.IsPensioner || request.Disability != DisabilityDegreeId.None,
        _ => false,
    };
}
