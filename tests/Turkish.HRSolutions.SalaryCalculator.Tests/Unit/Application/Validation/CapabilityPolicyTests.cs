using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Application.Validation;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Validation;

/// <summary>
/// Tests for which settings have an effect, asked through the metadata service.
/// </summary>
public sealed class CapabilityPolicyTests
{
    private static readonly ISalaryCalculatorMetadata Metadata = SalaryCalculatorMetadataBuilder.Create();

    // ═══════════════════════════════════════════════════════════════
    // Basic Validation Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task GetCapabilities_Should_ReturnCapabilities_When_ValidInput()
    {
        var result = Metadata.GetCapabilities(2024, EmployeeTypeId.Standard, false);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value).IsNotNull();
    }

    [Test]
    public async Task GetCapabilities_Should_Fail_When_YearNotSupported()
    {
        var result = Metadata.GetCapabilities(1900, EmployeeTypeId.Standard, false);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.YearNotSupported)).IsTrue();
    }

    [Test]
    public async Task GetCapabilities_Should_Fail_When_EmployeeTypeNotFound()
    {
        var result = Metadata.GetCapabilities(2024, EmployeeTypeId.FromId(99), false);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Errors.Any(e => e.Code == ErrorCode.InvalidEmployeeType)).IsTrue();
    }

    // ═══════════════════════════════════════════════════════════════
    // AGI Selection Capability Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    [MethodDataSource(nameof(AgiSelectionScenarios))]
    public async Task GetCapabilities_Should_DetermineAgiSelection_BasedOnEmployeeTypeAndYear(
        int year, int employeeTypeId, bool expectedDisabled)
    {
        var result = Metadata.GetCapabilities(year, EmployeeTypeId.FromId(employeeTypeId), false);

        await Assert.That(result.IsSuccess).IsTrue();
        var isDisabled = !result.Value.IsAvailable(Capability.AgiSelection);
        await Assert.That(isDisabled).IsEqualTo(expectedDisabled);
    }

    public static IEnumerable<Func<(int Year, int EmployeeTypeId, bool ExpectedDisabled)>> AgiSelectionScenarios()
    {
        // Pre-2022 (no min wage exemption), AGI applicable employee = enabled
        yield return () => (2021, 1, false); // Standard
        yield return () => (2021, 5, false); // Employer

        // Post-2022 (min wage exemption) = AGI disabled regardless of employee type
        yield return () => (2024, 1, true);
        yield return () => (2024, 5, true);
    }

    // ═══════════════════════════════════════════════════════════════
    // Education Type Capability Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    [MethodDataSource(nameof(EducationTypeScenarios))]
    public async Task GetCapabilities_Should_DetermineEducationType_BasedOnEmployeeType(
        int employeeTypeId, bool expectedDisabled)
    {
        var result = Metadata.GetCapabilities(2024, EmployeeTypeId.FromId(employeeTypeId), false);

        await Assert.That(result.IsSuccess).IsTrue();
        var isDisabled = !result.Value.IsAvailable(Capability.EducationType);
        await Assert.That(isDisabled).IsEqualTo(expectedDisabled);
    }

    public static IEnumerable<Func<(int EmployeeTypeId, bool ExpectedDisabled)>> EducationTypeScenarios()
    {
        yield return () => (1, true);  // Standard = disabled
        yield return () => (2, true);  // Teknokent 4691 = disabled
        yield return () => (3, false); // 5746 R&D = enabled (has education exemption)
        yield return () => (5, true);  // Employer = disabled
    }

    // ═══════════════════════════════════════════════════════════════
    // 5746 Discount Capability Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    [MethodDataSource(nameof(Discount5746Scenarios))]
    public async Task GetCapabilities_Should_Determine5746Discount_BasedOnPensionerAndEmployeeType(
        int employeeTypeId, bool isPensioner, bool expectedDisabled)
    {
        var result = Metadata.GetCapabilities(2024, EmployeeTypeId.FromId(employeeTypeId), isPensioner);

        await Assert.That(result.IsSuccess).IsTrue();
        var isDisabled = !result.Value.IsAvailable(Capability.Discount5746);
        await Assert.That(isDisabled).IsEqualTo(expectedDisabled);
    }

    public static IEnumerable<Func<(int EmployeeTypeId, bool IsPensioner, bool ExpectedDisabled)>> Discount5746Scenarios()
    {
        yield return () => (1, false, false); // Standard, not pensioner = enabled
        yield return () => (1, true, true);   // Standard, pensioner = disabled
        yield return () => (5, false, true);  // Employer (doesn't support 5746) = disabled
    }

    // ═══════════════════════════════════════════════════════════════
    // R&D Days Input Capability Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    [MethodDataSource(nameof(RnDDaysScenarios))]
    public async Task GetCapabilities_Should_DetermineRnDDaysInput_BasedOnEmployeeType(
        int employeeTypeId, bool expectedDisabled)
    {
        var result = Metadata.GetCapabilities(2024, EmployeeTypeId.FromId(employeeTypeId), false);

        await Assert.That(result.IsSuccess).IsTrue();
        var isDisabled = !result.Value.IsAvailable(Capability.RnDDaysInput);
        await Assert.That(isDisabled).IsEqualTo(expectedDisabled);
    }

    public static IEnumerable<Func<(int EmployeeTypeId, bool ExpectedDisabled)>> RnDDaysScenarios()
    {
        yield return () => (1, true);  // Standard = disabled
        yield return () => (2, false); // Teknokent 4691 = enabled
        yield return () => (3, false); // 5746 R&D = enabled
        yield return () => (5, true);  // Employer = disabled
    }

    // ═══════════════════════════════════════════════════════════════
    // Min Wage Exemption & AGI Calculation Capability Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    [MethodDataSource(nameof(MinWageExemptionScenarios))]
    public async Task GetCapabilities_Should_DetermineMinWageExemption_BasedOnYear(
        int year, bool minWageExemptionDisabled, bool agiCalculationDisabled)
    {
        var result = Metadata.GetCapabilities(year, EmployeeTypeId.Standard, false);

        await Assert.That(result.IsSuccess).IsTrue();

        var minWageDisabled = !result.Value.IsAvailable(Capability.MinWageExemption);
        var agiCalcDisabled = !result.Value.IsAvailable(Capability.AgiCalculation);

        await Assert.That(minWageDisabled).IsEqualTo(minWageExemptionDisabled);
        await Assert.That(agiCalcDisabled).IsEqualTo(agiCalculationDisabled);
    }

    public static IEnumerable<Func<(int Year, bool MinWageExemptionDisabled, bool AgiCalculationDisabled)>> MinWageExemptionScenarios()
    {
        // Pre-2022: MinWageExemption disabled, AGI calculation enabled
        yield return () => (2021, true, false);

        // 2022+: MinWageExemption enabled, AGI calculation disabled
        yield return () => (2024, false, true);
        yield return () => (2026, false, true);
    }
}
