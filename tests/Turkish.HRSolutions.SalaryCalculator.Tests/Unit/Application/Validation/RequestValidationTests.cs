using TUnit.Assertions.Enums;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Validation;

/// <summary>
/// Tests for what the calculator refuses and for what it warns about.
/// </summary>
public sealed class RequestValidationTests
{
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    private static readonly SalaryCalculationRequest Valid = new(CalculationMode.GrossToNet, 2024, MonthlyInput.Uniform(30_000m));

    [Test]
    public async Task Calculate_Should_SucceedWithoutWarnings_When_AllInputsAreValid()
    {
        var result = Calculator.Calculate(Valid);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Errors).IsEmpty();
    }

    [Test]
    [MethodDataSource(nameof(InvalidRequests))]
    [DisplayName("Refuses $reason")]
    public async Task Calculate_Should_Fail_When_TheInputIsInvalid(string reason, SalaryCalculationRequest request, ErrorCode expected)
    {
        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Select(error => error.Code)).Contains(expected).Because(reason);
    }

    public static IEnumerable<Func<(string Reason, SalaryCalculationRequest Request, ErrorCode Expected)>> InvalidRequests()
    {
        yield return () => ("no year", Valid with { Year = 0 }, ErrorCode.YearNotSpecified);
        yield return () => ("an unknown year", Valid with { Year = 1900 }, ErrorCode.YearNotSupported);
        yield return () => ("no employee type", Valid with { EmployeeType = EmployeeTypeId.FromId(0) }, ErrorCode.InvalidEmployeeType);
        yield return () => ("an unknown employee type", Valid with { EmployeeType = EmployeeTypeId.FromId(99) }, ErrorCode.InvalidEmployeeType);
        yield return () => ("no months", Valid with { Months = [] }, ErrorCode.InvalidMonthCount);
        yield return () => ("no list of months", Valid with { Months = null! }, ErrorCode.InvalidMonthCount);
        yield return () => ("a negative number of children", Valid with { Year = 2021, Agi = AgiSettings.Unmarried(-1) }, ErrorCode.InvalidNumberOfChildren);
        yield return () => ("the smallest number of children, in a year without AGI", Valid with { Agi = AgiSettings.MarriedSpouseWorking(int.MinValue) }, ErrorCode.InvalidNumberOfChildren);
        yield return () => ("six months", Valid with { Months = [.. Valid.Months.Take(6)] }, ErrorCode.InvalidMonthCount);
        yield return () => ("a negative salary", WithJanuary(-1_000m, 30, 0), ErrorCode.InvalidSalaryAmount);
        yield return () => ("thirteen months", Valid with { Months = [.. Valid.Months, Valid.Months[0]] }, ErrorCode.InvalidMonthCount);
        yield return () => ("negative worked days", WithJanuary(30_000m, -1, 0), ErrorCode.InvalidWorkedDays);
        yield return () => ("31 worked days", WithJanuary(30_000m, 31, 0), ErrorCode.InvalidWorkedDays);
        yield return () => ("negative R&D days", WithJanuary(30_000m, 30, -1), ErrorCode.InvalidRnDDays);
        yield return () => ("an undefined mode", Valid with { Mode = (CalculationMode)9 }, ErrorCode.InvalidCalculationMode);
        yield return () => ("an unknown disability degree", Valid with { Disability = DisabilityDegreeId.FromDegree(4) }, ErrorCode.InvalidDisabilityDegree);
        yield return () => ("an unknown education", Valid with { RnD = new RnDSettings(EducationTypeId.FromId(9)) }, ErrorCode.InvalidEducationType);
        yield return () => ("an undefined sector", Valid with { EmployerDiscount = (EmployerSector)9 }, ErrorCode.InvalidEmployerSector);
        yield return () => ("months in the wrong order", Valid with { Months = [.. Valid.Months.Reverse()] }, ErrorCode.InvalidMonthOrder);
        yield return () => (
            "the same month twice",
            Valid with { Months = [Valid.Months[0], Valid.Months[0], .. Valid.Months.Skip(2)] },
            ErrorCode.InvalidMonthOrder);
        yield return () => ("more R&D days than worked days", WithJanuary(30_000m, 15, 20), ErrorCode.RnDDaysExceedWorkedDays);
    }

    [Test]
    public async Task Calculate_Should_ReportEveryError_When_SeveralInputsAreWrong()
    {
        var request = new SalaryCalculationRequest(CalculationMode.GrossToNet, 1900, MonthlyInput.Uniform(-1m, 31, 32), EmployeeTypeId.FromId(99));

        var result = Calculator.Calculate(request);

        // Which errors are reported matters, not their order.
        await Assert.That(result.Errors.Select(e => e.Code).Distinct()).IsEquivalentTo(
        [
            ErrorCode.YearNotSupported,
            ErrorCode.InvalidEmployeeType,
            ErrorCode.InvalidSalaryAmount,
            ErrorCode.InvalidWorkedDays,
            ErrorCode.RnDDaysExceedWorkedDays,
        ], CollectionOrdering.Any);
    }

    [Test]
    public async Task Calculate_Should_AllowZeroSalary_For_NewHireScenarios()
    {
        // The Angular project allows months before the employee started, too.
        var result = Calculator.Calculate(WithJanuary(0m, 0, 0));

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.MonthlyBreakdowns[0].NetSalary).IsEqualTo(0m);
    }

    [Test]
    [MethodDataSource(nameof(UnusedSettings))]
    [DisplayName("Warns about $setting")]
    public async Task Calculate_Should_AddOneWarning_When_ASettingHasNoEffect(string setting, SalaryCalculationRequest request, ErrorCode expected)
    {
        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.HasWarnings).IsTrue();
        await Assert.That(result.Errors.Select(warning => warning.Code)).IsEquivalentTo([expected], CollectionOrdering.Matching).Because(setting);
    }

    public static IEnumerable<Func<(string Setting, SalaryCalculationRequest Request, ErrorCode Expected)>> UnusedSettings()
    {
        yield return () => ("an incentive for a pensioner", Valid with { IsPensioner = true, EmployeeType = EmployeeTypeId.Law6111 }, ErrorCode.IncentiveNotApplicable);
        yield return () => ("AGI since 2022", Valid with { Agi = AgiSettings.MarriedSpouseNotWorking(2) }, ErrorCode.AgiNotApplicable);
        yield return () => ("the discount for a pensioner", Valid with { IsPensioner = true, EmployerDiscount = EmployerSector.Manufacturing }, ErrorCode.EmployerDiscountNotApplicable);
        yield return () => ("R&D days of a standard employee", Valid with { Months = MonthlyInput.Uniform(30_000m, 30, 15) }, ErrorCode.RnDDaysNotApplicable);
        yield return () => ("the education of a standard employee", Valid with { RnD = RnDSettings.Doctorate() }, ErrorCode.EducationExemptionNotApplicable);
        yield return () => ("AGI in net from gross", Valid with { IsAgiIncludedInNet = true }, ErrorCode.AgiIncludedInNetNotApplicable);
        yield return () => ("AGI in net since 2022", Valid with { Mode = CalculationMode.NetToGross, IsAgiIncludedInNet = true }, ErrorCode.AgiIncludedInNetNotApplicable);
        yield return () => (
            "AGI in net from total cost",
            Valid with { Mode = CalculationMode.TotalToGross, IsAgiIncludedInNet = true },
            ErrorCode.AgiIncludedInNetNotApplicable);
    }

    [Test]
    public async Task Calculate_Should_NotWarn_When_AgiIsIncludedInNetToGross()
    {
        var result = Calculator.Calculate(Valid with { Year = 2020, Mode = CalculationMode.NetToGross, Agi = AgiSettings.Default, IsAgiIncludedInNet = true });

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.HasWarnings).IsFalse();
    }

    private static SalaryCalculationRequest WithJanuary(decimal salary, int workedDays, int rndDays) => Valid with
    {
        Months = [new MonthlyInput(MonthsOfYear.January, salary, workedDays, rndDays), .. Valid.Months.Skip(1)],
    };
}
