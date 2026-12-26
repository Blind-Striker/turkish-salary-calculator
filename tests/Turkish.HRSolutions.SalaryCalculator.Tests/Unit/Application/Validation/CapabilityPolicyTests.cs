namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Validation;

/// <summary>
/// Tests for which settings have an effect, asked through the metadata service. <see cref="RequestValidationTests"/> covers
/// the setting that depends on the calculation mode.
/// </summary>
public sealed class CapabilityPolicyTests
{
    private const int Standard = 1;
    private const int Teknokent4691 = 2;
    private const int RnD5746 = 3;
    private const int Employer = 5;
    private const int HiringIncentive = 7;

    private static readonly ISalaryCalculatorMetadata Metadata = SalaryCalculatorMetadataBuilder.Create();

    [Test]
    [Arguments(1900, Standard, ErrorCode.YearNotSupported)]
    [Arguments(2024, 99, ErrorCode.InvalidEmployeeType)]
    public async Task GetCapabilities_Should_Fail_When_YearOrEmployeeTypeIsUnknown(int year, int employeeTypeId, ErrorCode expected)
    {
        var result = Metadata.GetCapabilities(year, EmployeeTypeId.FromId(employeeTypeId));

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Select(e => e.Code)).Contains(expected);
    }

    /// <summary>
    /// AGI ended with 2021 and the minimum wage exemption began with 2022. Only law 5746 looks at the education.
    /// </summary>
    [Test]
    [Arguments(Capability.AgiSelection, 2021, Standard, true)]
    [Arguments(Capability.AgiSelection, 2021, Employer, true)]
    [Arguments(Capability.AgiSelection, 2024, Standard, false)]
    [Arguments(Capability.AgiSelection, 2024, Employer, false)]
    [Arguments(Capability.AgiCalculation, 2021, Standard, true)]
    [Arguments(Capability.AgiCalculation, 2024, Standard, false)]
    [Arguments(Capability.AgiCalculation, 2026, Standard, false)]
    [Arguments(Capability.MinWageExemption, 2021, Standard, false)]
    [Arguments(Capability.MinWageExemption, 2021, HiringIncentive, true)]
    [Arguments(Capability.MinWageExemption, 2024, Standard, true)]
    [Arguments(Capability.MinWageExemption, 2026, Standard, true)]
    [Arguments(Capability.EducationType, 2024, Standard, false)]
    [Arguments(Capability.EducationType, 2024, Teknokent4691, false)]
    [Arguments(Capability.EducationType, 2024, RnD5746, true)]
    [Arguments(Capability.EducationType, 2024, Employer, false)]
    [Arguments(Capability.RnDDaysInput, 2024, Standard, false)]
    [Arguments(Capability.RnDDaysInput, 2024, Teknokent4691, true)]
    [Arguments(Capability.RnDDaysInput, 2024, RnD5746, true)]
    [Arguments(Capability.RnDDaysInput, 2024, Employer, false)]
    [Arguments(Capability.EmployerDiscount, 2024, Standard, true)]
    [Arguments(Capability.EmployerDiscount, 2024, Employer, false)]
    public async Task GetCapabilities_Should_FollowTheYearAndTheEmployeeType(Capability capability, int year, int employeeTypeId, bool expected)
    {
        var result = Metadata.GetCapabilities(year, EmployeeTypeId.FromId(employeeTypeId));

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.IsAvailable(capability)).IsEqualTo(expected);
    }

    /// <summary>Before 2022 the setting decides the tax support of the hiring incentives, and a pensioner gets none.</summary>
    [Test]
    public async Task GetCapabilities_Should_Disable_The_Exemption_Of_A_Pensioner_With_A_Hiring_Incentive_Before_2022()
    {
        var result = Metadata.GetCapabilities(2021, EmployeeTypeId.FromId(HiringIncentive), isPensioner: true);

        await Assert.That(result.Value.IsAvailable(Capability.MinWageExemption)).IsFalse();
    }

    [Test]
    public async Task GetCapabilities_Should_DisableTheDiscount_When_TheEmployeeIsAPensioner()
    {
        var result = Metadata.GetCapabilities(2024, EmployeeTypeId.Standard, isPensioner: true);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.IsAvailable(Capability.EmployerDiscount)).IsFalse();
    }

    [Test]
    [Arguments(2020, CalculationMode.NetToGross, true)]
    [Arguments(2020, CalculationMode.GrossToNet, false)]
    [Arguments(2024, CalculationMode.NetToGross, false)]
    public async Task IsCapabilityAvailable_Should_OfferAgiInNet_Only_When_SearchingFromNetInAYearWithAgi(int year, CalculationMode mode, bool expected)
    {
        await Assert.That(Metadata.IsCapabilityAvailable(Capability.AgiIncludedInNet, year, mode: mode)).IsEqualTo(expected);
    }
}
