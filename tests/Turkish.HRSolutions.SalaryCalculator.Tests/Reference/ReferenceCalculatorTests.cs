using Turkish.HRSolutions.SalaryCalculator.Application.Services;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// Compares the library with what independent public calculators answered for the same input.
/// </summary>
public sealed class ReferenceCalculatorTests
{
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    [MethodDataSource(typeof(ReferenceScenario), nameof(ReferenceScenario.All))]
    [DisplayName("Reference: $scenario")]
    public async Task Calculate_Should_Match_The_Public_Calculator(ReferenceScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);

        await Assert.That(scenario.Differences(Calculator.Calculate(scenario.Request))).IsEmpty();
    }

    [Test]
    [MethodDataSource(typeof(RnDReferenceScenario), nameof(RnDReferenceScenario.All))]
    [DisplayName("Reference R&D: $scenario")]
    public async Task Calculate_Should_Match_The_Public_RnDCalculator(RnDReferenceScenario scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);

        await Assert.That(scenario.Differences(Calculator.Calculate(scenario.Request))).IsEmpty();
    }
}
