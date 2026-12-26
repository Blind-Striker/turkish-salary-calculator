using Turkish.HRSolutions.SalaryCalculator.Application.Services;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

public sealed class LawExamplesTests
{
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    [MethodDataSource(typeof(LawExamples), nameof(LawExamples.All))]
    [DisplayName("Law: $example")]
    public async Task Calculate_Should_GiveTheAmountOfTheLaw(LawExample example)
    {
        ArgumentNullException.ThrowIfNull(example);

        await Assert.That(example.Differences(Calculator.Calculate(example.Request))).IsEmpty();
    }

    [Test]
    [MethodDataSource(typeof(LawExamples), nameof(LawExamples.Refusals))]
    [DisplayName("Law: $refusal")]
    public async Task Calculate_Should_Refuse_What_TheLawDoesNotKnow(LawRefusal refusal)
    {
        ArgumentNullException.ThrowIfNull(refusal);

        await Assert.That(refusal.Differences(Calculator.Calculate(refusal.Request))).IsEmpty();
    }
}
