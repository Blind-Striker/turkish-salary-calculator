using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The worked examples of Income Tax Communiqué 319 (Official Gazette 31732, 27 January 2022), which explains the minimum
/// wage exemption. They are the closest thing to an answer key that the law has.
/// </summary>
public sealed class CommuniqueExamplesTests
{
    private const decimal Kurus = 0.01m;

    private static readonly ISalaryCalculator Calculator =
        SalaryCalculatorBuilder.Create(config => config.WithCustomYearProvider(new JanuaryWageOf2022()));

    [Test]
    [DisplayName("Example 4: a pensioner gets the exemption of a standard employee")]
    public async Task Calculate_Should_GiveTheExemptionOfAStandardEmployee_When_ThePersonIsAPensioner()
    {
        var january = Calculator
            .Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2022, MonthlyInput.Uniform(5_004m), IsPensioner: true))
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(january.EmployeeIncomeTax).IsEqualTo(694.31m).Within(Kurus);
        await Assert.That(january.EmployeeIncomeTaxExemptionAmount).IsEqualTo(638.01m).Within(Kurus);
    }

    [Test]
    [DisplayName("Article 6(2): the exemption is not divided by the worked days, for a pensioner either")]
    public async Task Calculate_Should_GiveTheWholeExemption_When_APensionerWorksHalfAMonth()
    {
        var january = Calculator
            .Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2022, MonthlyInput.Uniform(20_000m, workedDays: 15), IsPensioner: true))
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(january.EmployeeIncomeTaxExemptionAmount).IsEqualTo(638.01m).Within(Kurus);
    }

    [Test]
    [Arguments(1, 638.01)]
    [Arguments(8, 739.37)]
    [Arguments(12, 850.68)]
    [DisplayName("Example 6: the disability deduction does not lower the exemption, month $month")]
    public async Task Calculate_Should_NotLowerTheExemption_When_ThePersonIsDisabled(int month, decimal exemption)
    {
        var breakdown = Calculator
            .Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2022, MonthlyInput.Uniform(9_000m), Disability: DisabilityDegreeId.Third))
            .Value
            .MonthlyBreakdowns[month - 1];

        await Assert.That(breakdown.EmployeeIncomeTaxExemptionAmount).IsEqualTo(exemption).Within(Kurus);
    }

    [Test]
    [DisplayName("Example 7: a person hired on 16 September gets the exemption of a full month, from the first bracket on")]
    public async Task Calculate_Should_StartAtTheFirstBracket_When_ThePersonIsHiredDuringTheYear()
    {
        var months = MonthsOfYear.AllMonths.Select(month => month.Number switch
        {
            < 9 => new MonthlyInput(month, 0m, 0),
            9 => new MonthlyInput(month, 10_000m, 15),
            _ => new MonthlyInput(month, 10_000m),
        }).ToList();

        var breakdowns = Calculator.Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2022, months)).Value.MonthlyBreakdowns;

        await Assert.That(breakdowns[8].EmployeeIncomeTax).IsEqualTo(637.50m).Within(Kurus);
        await Assert.That(breakdowns[8].EmployeeIncomeTaxExemptionAmount).IsEqualTo(637.50m).Within(Kurus);
        await Assert.That(breakdowns[9].EmployeeIncomeTaxExemptionAmount).IsEqualTo(638.01m).Within(Kurus);
    }

    /// <summary>The communiqué is older than the raise of July 2022, so its examples use the January wage all year.</summary>
    private sealed class JanuaryWageOf2022 : IYearParameterProvider
    {
        private static readonly YearParameter Year2022 = YearParameterProvider.Embedded.GetParameter(2022)!;

        public IReadOnlyList<int> AvailableYears => [2022];

        public YearParameter? GetParameter(int year)
            => HasYear(year) ? Year2022 with { MinGrossWages = [Year2022.MinGrossWages.Single(wage => wage.StartMonth == 1)] } : null;

        public bool HasYear(int year) => year == 2022;
    }
}
