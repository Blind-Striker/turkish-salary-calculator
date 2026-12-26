using System.Collections.Immutable;
namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Requests;

public sealed class SalaryCalculationRequestTests
{
    // ═══════════════════════════════════════════════════════════════
    // Record Construction Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task Constructor_Should_SetAllProperties_When_Provided()
    {
        // Arrange
        var months = MonthlyInput.Uniform(50_000m);
        var agi = new AgiSettings(SpouseStatus.SpouseNotWorking, 2);
        var rnd = new RnDSettings(EducationTypeId.Doctorate);

        // Act
        var request = new SalaryCalculationRequest(
            CalculationMode.NetToGross,
            2025,
            months,
            EmployeeTypeId.Teknokent4691,
            DisabilityDegreeId.First,
            IsPensioner: true,
            ApplyMinWageExemption: false,
            EmployerDiscount: EmployerSector.Manufacturing,
            agi,
            rnd,
            IsAgiIncludedInNet: true);

        // Assert
        await Assert.That(request.Mode).IsEqualTo(CalculationMode.NetToGross);
        await Assert.That(request.Year).IsEqualTo(2025);
        await Assert.That(request.Months).IsEqualTo(months);
        await Assert.That(request.EmployeeType).IsEqualTo(EmployeeTypeId.Teknokent4691);
        await Assert.That(request.Disability).IsEqualTo(DisabilityDegreeId.First);
        await Assert.That(request.IsPensioner).IsTrue();
        await Assert.That(request.ApplyMinWageExemption).IsFalse();
        await Assert.That(request.EmployerDiscount).IsEqualTo(EmployerSector.Manufacturing);
        await Assert.That(request.Agi).IsEqualTo(agi);
        await Assert.That(request.RnD).IsEqualTo(rnd);
        await Assert.That(request.IsAgiIncludedInNet).IsTrue();
    }

    [Test]
    public async Task Constructor_Should_DefaultEmployeeType_To_Standard_When_NotSpecified()
    {
        // Arrange & Act
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2025,
            MonthlyInput.Uniform(50_000m));

        // Assert
        await Assert.That(request.EmployeeType).IsEqualTo(EmployeeTypeId.Standard);
    }

    [Test]
    public async Task Constructor_Should_DefaultDisability_To_None_When_NotSpecified()
    {
        // Arrange & Act
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2025,
            MonthlyInput.Uniform(50_000m));

        // Assert
        await Assert.That(request.Disability).IsEqualTo(DisabilityDegreeId.None);
    }

    [Test]
    public async Task Constructor_Should_DefaultApplyMinWageExemption_To_True()
    {
        // Arrange & Act
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2025,
            MonthlyInput.Uniform(50_000m));

        // Assert
        await Assert.That(request.ApplyMinWageExemption).IsTrue();
    }

    [Test]
    public async Task Constructor_Should_DefaultOptionalFlags_To_False()
    {
        // Arrange & Act
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2025,
            MonthlyInput.Uniform(50_000m));

        // Assert
        await Assert.That(request.IsPensioner).IsFalse();
        await Assert.That(request.EmployerDiscount).IsNull();
        await Assert.That(request.IsAgiIncludedInNet).IsFalse();
    }

    [Test]
    public async Task Constructor_Should_DefaultOptionalSettings_To_Null()
    {
        // Arrange & Act
        var request = new SalaryCalculationRequest(
            CalculationMode.GrossToNet,
            2025,
            MonthlyInput.Uniform(50_000m));

        // Assert
        await Assert.That(request.Agi).IsNull();
        await Assert.That(request.RnD).IsNull();
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - Basic
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task For_Should_CreateBuilder_With_Year()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .Build();

        // Assert
        await Assert.That(request.Year).IsEqualTo(2025);
    }

    [Test]
    public async Task Build_Should_ThrowInvalidOperation_When_MonthsNotSpecified()
    {
        // Arrange
        var builder = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet);

        // Act & Assert
        await Assert.That(builder.Build)
            .Throws<InvalidOperationException>()
            .WithMessageContaining("Monthly input data is required", StringComparison.Ordinal);
    }

    [Test]
    public async Task Build_Should_ThrowInvalidOperation_When_MonthsEmpty()
    {
        // Arrange
        var builder = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths([]);

        // Act & Assert
        await Assert.That(builder.Build)
            .Throws<InvalidOperationException>()
            .WithMessageContaining("Monthly input data is required", StringComparison.Ordinal);
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - Direction
    // ═══════════════════════════════════════════════════════════════

    [Test]
    [Arguments(CalculationMode.GrossToNet)]
    [Arguments(CalculationMode.NetToGross)]
    [Arguments(CalculationMode.TotalToGross)]
    public async Task For_Should_Carry_The_Direction(CalculationMode mode)
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, mode)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .Build();

        // Assert
        await Assert.That(request.Mode).IsEqualTo(mode);
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - Employee Configuration
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task WithEmployeeType_Should_SetEmployeeType()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .WithEmployeeType(EmployeeTypeId.Teknokent4691)
            .Build();

        // Assert
        await Assert.That(request.EmployeeType).IsEqualTo(EmployeeTypeId.Teknokent4691);
    }

    [Test]
    public async Task WithDisability_Should_SetDisability()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .WithDisability(DisabilityDegreeId.Second)
            .Build();

        // Assert
        await Assert.That(request.Disability).IsEqualTo(DisabilityDegreeId.Second);
    }

    [Test]
    public async Task AsPensioner_Should_SetIsPensionerTrue_By_Default()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .AsPensioner()
            .Build();

        // Assert
        await Assert.That(request.IsPensioner).IsTrue();
    }

    [Test]
    public async Task AsPensioner_Should_SetIsPensionerFalse_When_Specified()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .AsPensioner(false)
            .Build();

        // Assert
        await Assert.That(request.IsPensioner).IsFalse();
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - Tax/Discount Settings
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task WithMinWageExemption_Should_SetApplyMinWageExemption()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .WithMinWageExemption(false)
            .Build();

        // Assert
        await Assert.That(request.ApplyMinWageExemption).IsFalse();
    }

    [Test]
    public async Task WithEmployerDiscount_Should_SetTheSector()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .WithEmployerDiscount(EmployerSector.Manufacturing)
            .Build();

        // Assert
        await Assert.That(request.EmployerDiscount).IsEqualTo(EmployerSector.Manufacturing);
    }

    [Test]
    public async Task WithEmployerDiscount_Should_LeaveOutTheDiscount_When_SectorIsNull()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .WithEmployerDiscount(null)
            .Build();

        // Assert
        await Assert.That(request.EmployerDiscount).IsNull();
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - AGI Settings
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task WithAgi_Should_SetAgiSettings()
    {
        // Arrange
        var agi = new AgiSettings(SpouseStatus.SpouseNotWorking, 3);

        // Act
        var request = SalaryCalculationRequest.For(2021, CalculationMode.GrossToNet) // Pre-2022 year
            .WithMonths(MonthlyInput.Uniform(30_000m))
            .WithAgi(agi)
            .Build();

        // Assert
        await Assert.That(request.Agi).IsNotNull();
        await Assert.That(request.Agi!.SpouseStatus).IsEqualTo(SpouseStatus.SpouseNotWorking);
        await Assert.That(request.Agi.NumberOfChildren).IsEqualTo(3);
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - R&D Settings
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task WithRnD_Should_SetRnDSettings()
    {
        // Arrange
        var rnd = new RnDSettings(EducationTypeId.Doctorate);

        // Act
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(80_000m))
            .WithEmployeeType(EmployeeTypeId.RnD5746)
            .WithRnD(rnd)
            .Build();

        // Assert
        await Assert.That(request.RnD).IsNotNull();
        await Assert.That(request.RnD!.Education).IsEqualTo(EducationTypeId.Doctorate);
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - NetToGross Specific
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task WithAgiIncludedInNet_Should_SetIsAgiIncludedInNetTrue_By_Default()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2021, CalculationMode.NetToGross)
            .WithMonths(MonthlyInput.Uniform(25_000m))
            .WithAgiIncludedInNet()
            .Build();

        // Assert
        await Assert.That(request.IsAgiIncludedInNet).IsTrue();
    }

    [Test]
    public async Task WithAgiIncludedInNet_Should_SetIsAgiIncludedInNetFalse_When_Specified()
    {
        // Arrange & Act
        var request = SalaryCalculationRequest.For(2021, CalculationMode.NetToGross)
            .WithMonths(MonthlyInput.Uniform(25_000m))
            .WithAgiIncludedInNet(false)
            .Build();

        // Assert
        await Assert.That(request.IsAgiIncludedInNet).IsFalse();
    }

    // ═══════════════════════════════════════════════════════════════
    // Builder Tests - Fluent Chaining
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task Builder_Should_SupportFullFluentChain()
    {
        // Arrange
        var agi = new AgiSettings(SpouseStatus.SpouseWorking, 1);
        var rnd = new RnDSettings(EducationTypeId.MastersOrFundamentalSciencesBachelors);

        // Act
        var request = SalaryCalculationRequest.For(2021, CalculationMode.NetToGross)
            .WithMonths(MonthlyInput.Uniform(40_000m))
            .WithEmployeeType(EmployeeTypeId.RnD5746)
            .WithDisability(DisabilityDegreeId.Third)
            .AsPensioner()
            .WithMinWageExemption(false)
            .WithEmployerDiscount(EmployerSector.Manufacturing)
            .WithAgi(agi)
            .WithRnD(rnd)
            .WithAgiIncludedInNet()
            .Build();

        // Assert
        await Assert.That(request.Year).IsEqualTo(2021);
        await Assert.That(request.Mode).IsEqualTo(CalculationMode.NetToGross);
        await Assert.That(request.Months.Count).IsEqualTo(12);
        await Assert.That(request.EmployeeType).IsEqualTo(EmployeeTypeId.RnD5746);
        await Assert.That(request.Disability).IsEqualTo(DisabilityDegreeId.Third);
        await Assert.That(request.IsPensioner).IsTrue();
        await Assert.That(request.ApplyMinWageExemption).IsFalse();
        await Assert.That(request.EmployerDiscount).IsEqualTo(EmployerSector.Manufacturing);
        await Assert.That(request.Agi).IsEqualTo(agi);
        await Assert.That(request.RnD).IsEqualTo(rnd);
        await Assert.That(request.IsAgiIncludedInNet).IsTrue();
    }

    [Test]
    public async Task Builder_Should_AllowOverridingPreviousValues()
    {
        // Arrange & Act - Set the employee type twice, last one wins
        var request = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithEmployeeType(EmployeeTypeId.Teknokent4691)
            .WithEmployeeType(EmployeeTypeId.RnD5746)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .Build();

        // Assert
        await Assert.That(request.EmployeeType).IsEqualTo(EmployeeTypeId.RnD5746);
    }

    // ═══════════════════════════════════════════════════════════════
    // Record Equality Tests
    // ═══════════════════════════════════════════════════════════════

    [Test]
    public async Task Record_Should_BeEqual_When_SameValues()
    {
        // Arrange
        var months = MonthlyInput.Uniform(50_000m);
        var request1 = new SalaryCalculationRequest(CalculationMode.GrossToNet, 2025, months);
        var request2 = new SalaryCalculationRequest(CalculationMode.GrossToNet, 2025, months);

        // Assert
        await Assert.That(request1).IsEqualTo(request2);
        await Assert.That(request1.GetHashCode()).IsEqualTo(request2.GetHashCode());
    }

    [Test]
    public async Task Record_Should_NotBeEqual_When_DifferentMode()
    {
        // Arrange
        var months = MonthlyInput.Uniform(50_000m);
        var request1 = new SalaryCalculationRequest(CalculationMode.GrossToNet, 2025, months);
        var request2 = new SalaryCalculationRequest(CalculationMode.NetToGross, 2025, months);

        // Assert
        await Assert.That(request1).IsNotEqualTo(request2);
    }

    [Test]
    public async Task Record_Should_SupportWith_Expression()
    {
        // Arrange
        var original = SalaryCalculationRequest.For(2025, CalculationMode.GrossToNet)
            .WithMonths(MonthlyInput.Uniform(50_000m))
            .Build();

        // Act
        var modified = original with { Mode = CalculationMode.NetToGross };

        // Assert
        await Assert.That(modified.Mode).IsEqualTo(CalculationMode.NetToGross);
        await Assert.That(modified.Year).IsEqualTo(original.Year);
        await Assert.That(modified.Months).IsEqualTo(original.Months);
    }

    [Test]
    public async Task Builder_Should_Keep_Its_Own_Copy_Of_The_Months()
    {
        var months = MonthlyInput.Uniform(60_000m).ToArray();
        var builder = SalaryCalculationRequest.For(2026, CalculationMode.GrossToNet).WithMonths(months);

        months[0] = new MonthlyInput(MonthsOfYear.January, 120_000m);

        await Assert.That(builder.Build().Months[0].Salary).IsEqualTo(60_000m);
        await Assert.That(() => builder.WithMonths(default(ImmutableArray<MonthlyInput>)).Build()).Throws<InvalidOperationException>().WithMessageContaining("WithMonths", StringComparison.Ordinal);
    }

    [Test]
    public async Task A_Default_Builder_Should_Have_The_Documented_Defaults()
    {
        var request = default(SalaryCalculationRequestBuilder).WithMonths(MonthlyInput.Uniform(60_000m)).Build();

        await Assert.That(request.ApplyMinWageExemption).IsTrue();
    }

    [Test]
    public async Task Months_Should_NotChange_When_TheCallerChangesTheArray()
    {
        MonthlyInput[] months = [.. MonthlyInput.Uniform(60_000m)];
        var request = new SalaryCalculationRequest(CalculationMode.GrossToNet, 2026, months);
        var copy = request with { Months = months };

        months[0] = new MonthlyInput(MonthsOfYear.January, 0m);

        await Assert.That(request.Months[0].Salary).IsEqualTo(60_000m);
        await Assert.That(copy.Months[0].Salary).IsEqualTo(60_000m);
    }
}
