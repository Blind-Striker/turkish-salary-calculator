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

    [Test]
    public async Task Calculate_Should_FailWithYearNotSpecified_When_YearIsZero()
    {
        var request = CreateValidRequest() with
        {
            Year = 0
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.YearNotSpecified)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithYearNotSupported_When_YearDoesNotExist()
    {
        var request = CreateValidRequest() with
        {
            Year = 1900
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.YearNotSupported)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithMissingEmployeeType_When_EmployeeTypeIsZero()
    {
        var request = CreateValidRequest() with
        {
            EmployeeType = EmployeeTypeId.FromId(0)
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.InvalidEmployeeType)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithInvalidMonthCount_When_NoMonthsProvided()
    {
        var request = CreateValidRequest() with
        {
            Months = []
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.InvalidMonthCount)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithInvalidMonthCount_When_NotTwelveMonths()
    {
        var request = CreateValidRequest() with
        {
            Months =
            [
                .. MonthsOfYear.AllMonths.Take(6).Select(m => new MonthlyInput(m, 30_000m)),
            ],
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.InvalidMonthCount)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithInvalidSalaryAmount_When_SalaryIsNegative()
    {
        // Negative salary should be rejected
        var months = MonthsOfYear.AllMonths
            .Select((m, i) => new MonthlyInput(m, i == 0 ? -1000m : 30_000m))
            .ToList();
        var request = CreateValidRequest() with
        {
            Months = months
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.InvalidSalaryAmount)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_AllowZeroSalary_For_NewHireScenarios()
    {
        // Zero salary is allowed for months where employee didn't work (new hire scenarios)
        // This aligns with Angular behavior
        var months = MonthsOfYear.AllMonths
            .Select((m, i) => new MonthlyInput(m, i < 2 ? 0m : 30_000m, i < 2 ? 0 : 30))
            .ToList();
        var request = CreateValidRequest() with
        {
            Months = months
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithInvalidWorkedDays_When_WorkedDaysExceedsThirty()
    {
        var months = MonthsOfYear.AllMonths
            .Select((m, i) => new MonthlyInput(m, 30_000m, i == 0 ? 31 : 30))
            .ToList();
        var request = CreateValidRequest() with
        {
            Months = months
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.InvalidWorkedDays)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_FailWithRnDDaysExceedWorkedDays_When_RnDDaysGreaterThanWorkedDays()
    {
        var months = MonthsOfYear.AllMonths
            .Select((m, i) => new MonthlyInput(m, 30_000m, i == 0 ? 15 : 30, i == 0 ? 20 : 0))
            .ToList();
        var request = CreateValidRequest() with
        {
            Months = months
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.RnDDaysExceedWorkedDays)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_Succeed_When_AllInputsAreValid()
    {
        var request = CreateValidRequest();

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [Arguments(CalculationMode.GrossToNet, true)]
    [Arguments(CalculationMode.NetToGross, false)]
    [Arguments(CalculationMode.TotalToGross, true)]
    public async Task Calculate_Should_AddWarning_When_AgiIncludedInNetHasNoEffectInTheMode(CalculationMode mode, bool expectedWarning)
    {
        var request = CreateValidRequest() with
        {
            Mode = mode,
            IsAgiIncludedInNet = true,
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Warnings.Any(w => w.Code == ErrorCode.AgiIncludedInNetNotApplicable)).IsEqualTo(expectedWarning);
    }

    [Test]
    public async Task Calculate_Should_AddWarning_When_EducationProvidedButNotUsedByTheEmployeeType()
    {
        var request = CreateValidRequest() with
        {
            RnD = RnDSettings.Doctorate(),
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Warnings.Any(w => w.Code == ErrorCode.EducationExemptionNotApplicable)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_AddWarning_When_AgiSettingsProvidedButAgiDisabled()
    {
        var request = CreateValidRequest() with
        {
            Year = 2024, // Min wage exemption year = AGI disabled
            Agi = new AgiSettings(SpouseStatus.SpouseNotWorking, 2),
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Warnings.Any(w => w.Code == ErrorCode.AgiNotApplicable)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_AddWarning_When_5746DiscountRequestedButDisabled()
    {
        var request = CreateValidRequest() with
        {
            IsPensioner = true, // Pensioner = 5746 disabled
            Apply5746Discount = true,
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Warnings.Any(w => w.Code == ErrorCode.Discount5746NotApplicable)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_AddWarning_When_RnDDaysProvidedButRnDDisabled()
    {
        var months = MonthsOfYear.AllMonths
            .Select(m => new MonthlyInput(m, 30_000m, 30, 15))
            .ToList();
        var request = CreateValidRequest() with
        {
            EmployeeType = EmployeeTypeId.Standard, // Standard = R&D disabled
            Months = months,
        };

        var result = Calculator.Calculate(request);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Warnings.Any(w => w.Code == ErrorCode.RnDDaysNotApplicable)).IsTrue();
    }

    [Test]
    public async Task Calculate_Should_ReportEveryError_When_SeveralInputsAreWrong()
    {
        var request = new SalaryCalculationRequest(CalculationMode.GrossToNet, 1900, MonthlyInput.Uniform(-1m, 31, 32), EmployeeTypeId.FromId(99));

        var result = Calculator.Calculate(request);

        await Assert.That(result.Errors.Select(e => e.Code).Distinct()).IsEquivalentTo(
        [
            ErrorCode.YearNotSupported,
            ErrorCode.InvalidEmployeeType,
            ErrorCode.InvalidSalaryAmount,
            ErrorCode.InvalidWorkedDays,
            ErrorCode.RnDDaysExceedWorkedDays,
        ]);
    }

    private static SalaryCalculationRequest CreateValidRequest() => new(CalculationMode.GrossToNet, 2024, MonthlyInput.Uniform(30_000m));
}
