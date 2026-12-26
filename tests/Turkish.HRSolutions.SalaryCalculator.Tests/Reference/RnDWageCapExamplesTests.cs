using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The worked examples of Income Tax Communiqué 331 (law 4691) and of Communiqué 10 on law 5746, both in Official Gazette
/// 33007 of 4 September 2025. They explain that the R&amp;D tax incentive stops at forty times the gross minimum wage.
/// </summary>
public sealed class RnDWageCapExamplesTests
{
    private const decimal Kurus = 0.01m;
    private const decimal StampTaxRate = 0.00759m;
    private const decimal Cap2025 = 40 * 26_005.50m;

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    [DisplayName("331, example 1: 4691, hired in September with 1,400,000 TRY")]
    public async Task Calculate_Should_TaxWhatIsAboveTheCap_When_4691()
    {
        var september = September(EmployeeTypeId.Teknokent4691, 1_400_000m, firstMonth: 9);

        await Assert.That(september.EmployeeIncomeTax).IsEqualTo(352_760.33m).Within(Kurus);
        await Assert.That(september.EmployeeIncomeTaxExemptionAmount).IsEqualTo(3_315.70m).Within(Kurus);
        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo(246_543.70m).Within(Kurus);
        await Assert.That(september.EmployerFinalIncomeTax).IsEqualTo(102_900.93m).Within(Kurus);
    }

    [Test]
    [DisplayName("331, example 2: 4691, 800,000 TRY stays below the cap")]
    public async Task Calculate_Should_PayNoTax_When_TheWageIsBelowTheCap()
    {
        var september = September(EmployeeTypeId.Teknokent4691, 800_000m, firstMonth: 9);

        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo(173_785.12m).Within(Kurus);
        await Assert.That(september.EmployerFinalIncomeTax).IsEqualTo(0m).Within(Kurus);
    }

    [Test]
    [DisplayName("331, example 3: 4691, 1,500,000 TRY since January")]
    public async Task Calculate_Should_PutTheCapOnTopOfTheEarlierMonths()
    {
        var september = September(EmployeeTypeId.Teknokent4691, 1_500_000m, firstMonth: 1);

        await Assert.That(september.EmployeeIncomeTaxExemptionAmount).IsEqualTo(4_420.93m).Within(Kurus);
        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo(411_667.07m).Within(Kurus);
        await Assert.That(september.EmployerFinalIncomeTax).IsEqualTo(172_209.52m).Within(Kurus);
    }

    [Test]
    [DisplayName("5746, example 1: a doctor hired in September with 1,300,000 TRY")]
    public async Task Calculate_Should_TakeTheShareOfTheEducation_When_5746()
    {
        var september = September(EmployeeTypeId.RnD5746, 1_300_000m, firstMonth: 9);

        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo(234_216.52m).Within(Kurus);
        await Assert.That(september.EmployerFinalIncomeTax).IsEqualTo(80_228.11m).Within(Kurus);
    }

    /// <summary>Law 4691, temporary article 2, and law 5746, article 3(4), both as changed by law 7555.</summary>
    [Test]
    [Arguments(2)]
    [Arguments(3)]
    [Arguments(8)]
    [Arguments(9)]
    public async Task Calculate_Should_CapTheStampTax_ForEveryRnDType(int typeId)
    {
        var september = September(EmployeeTypeId.FromId(typeId), 1_400_000m, firstMonth: 9);

        await Assert.That(september.EmployerStampTax).IsEqualTo((1_400_000m - Cap2025) * StampTaxRate).Within(Kurus);
    }

    /// <summary>The rule of the examples for cases that they do not show. The amounts follow from the 2025 brackets.</summary>
    [Test]
    [Arguments(8, 1_400_000, 30, 30, true, 246_543.70, 113_140.60)]
    [Arguments(2, 1_050_000, 30, 30, true, 241_285.12, 0)]
    [Arguments(2, 1_400_000, 30, 30, false, 249_859.40, 102_900.93)]
    [Arguments(2, 2_800_000, 15, 15, true, 246_543.70, 108_020.76)]
    public async Task Calculate_Should_CapTheIncomeTax_InOtherCases(
        int typeId, decimal gross, int workedDays, int rndDays, bool hasExemption, decimal incentive, decimal incomeTaxToPay)
    {
        var september = Year(EmployeeTypeId.FromId(typeId), gross, firstMonth: 9, rndDays, workedDays, hasExemption)[8];

        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo(incentive).Within(Kurus);
        await Assert.That(september.EmployerFinalIncomeTax).IsEqualTo(incomeTaxToPay).Within(Kurus);
    }

    [Test]
    public async Task Calculate_Should_UseTheMinimumWageOfTheYear()
    {
        // (190,000 x 15 %) + (210,000 x 20 %) + (921,200 x 27 %) - (33,030 x 85 % x 15 %)
        const decimal incentive = 319_224m - 4_211.33m;

        var january = Calculator
            .Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2026, MonthlyInput.Uniform(2_000_000m, 30, 30), EmployeeTypeId.Teknokent4691))
            .Value
            .MonthlyBreakdowns[0];

        await Assert.That(january.EmployerIncomeTaxExemptionAmount).IsEqualTo(incentive).Within(Kurus);
    }

    [Test]
    [Arguments(2, 246_543.70)]
    [Arguments(3, 234_216.52)]
    public async Task Calculate_Should_NotGiveMoreThanForAFullMonth_When_OnlySomeDaysAreForRnD(int typeId, decimal largestIncentive)
    {
        var september = Year(EmployeeTypeId.FromId(typeId), 3_000_000m, firstMonth: 9, rndDays: 15)[8];

        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo(largestIncentive).Within(Kurus);

        // Half of the wage is above the cap, and half of the minimum wage exemption belongs to the other days.
        await Assert.That(september.EmployerStampTax)
            .IsEqualTo(((3_000_000m - Cap2025) * StampTaxRate) - (september.EmployeeStampTaxExemption / 2))
            .Within(Kurus);
    }

    [Test]
    public async Task Calculate_Should_LeaveTheWageUncapped_Before_August2025()
    {
        var months = Year(EmployeeTypeId.Teknokent4691, 1_400_000m, firstMonth: 1, rndDays: 30);

        await Assert.That(months[6].EmployerFinalIncomeTax).IsEqualTo(0m).Within(Kurus);
        await Assert.That(months[7].EmployerFinalIncomeTax).IsGreaterThan(0m);
    }

    [Test]
    public async Task Calculate_Should_CompareTheCapWithTheWageOfTheRnDDays()
    {
        // Half of 1,400,000 TRY is for R&D and stays below the cap, so half of the tax after the exemption is left out.
        var september = Year(EmployeeTypeId.Teknokent4691, 1_400_000m, firstMonth: 9, rndDays: 15)[8];

        await Assert.That(september.EmployerIncomeTaxExemptionAmount).IsEqualTo((352_760.33m - 3_315.70m) / 2).Within(Kurus);
    }

    private static MonthlyBreakdown September(EmployeeTypeId type, decimal gross, int firstMonth) => Year(type, gross, firstMonth, rndDays: 30)[8];

    private static IReadOnlyList<MonthlyBreakdown> Year(
        EmployeeTypeId type, decimal gross, int firstMonth, int rndDays, int workedDays = 30, bool hasExemption = true)
    {
        var months = MonthsOfYear.AllMonths.Select(month => month.Number < firstMonth ? new MonthlyInput(month, 0m, 0) : new MonthlyInput(month, gross, workedDays, rndDays));
        var education = type == EmployeeTypeId.RnD5746 ? RnDSettings.DoctorateOrFundamentalSciencesMasters() : null;
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet, 2025, [.. months], type, ApplyMinWageExemption: hasExemption, RnD: education);

        return Calculator.Calculate(request).Value.MonthlyBreakdowns;
    }
}
