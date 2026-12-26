using System.Diagnostics.Contracts;
using TUnit.Assertions.Enums;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Builders;

public sealed class CalculationTests
{
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    public async Task A_Calculation_Should_Keep_Its_Settings_When_Another_Is_Derived_From_It()
    {
        var ordinary = Calculator.UseGrossToNet().ForYear(2026);

        var pensioner = ordinary.AsPensioner().Calculate(60_000m).Value.MonthlyBreakdowns[0];
        var january = ordinary.Calculate(60_000m).Value.MonthlyBreakdowns[0];

        await Assert.That(january.NetSalary).IsEqualTo(47_356.62m).Within(0.005m);
        await Assert.That(pensioner.EmployeeUnemploymentInsuranceDeduction).IsEqualTo(0m);
    }

    [Test]
    public async Task WithAgi_Should_Replace_The_Whole_Setting()
    {
        var request = Calculator.UseGrossToNet().ForYear(2021)
            .WithAgi(AgiSettings.MarriedSpouseNotWorking(2))
            .WithAgi(new AgiSettings(NumberOfChildren: 1))
            .Build(MonthlyInput.Uniform(10_000m));

        await Assert.That(request.Agi).IsEqualTo(AgiSettings.Unmarried(1));
    }

    [Test]
    public async Task Calculate_Should_Explain_A_Default_Value()
    {
        await Assert.That(() => default(Calculation<GrossToNet>).Calculate(60_000m))
            .Throws<InvalidOperationException>()
            .WithMessageContaining("UseGrossToNet", StringComparison.Ordinal);
    }

    [Test]
    public async Task Calculate_Should_Return_The_Errors_Of_The_Months_And_Of_The_Request()
    {
        var result = Calculator.UseGrossToNet().ForYear(1999).Calculate(MonthlyInput.FillForward((MonthsOfYear.March, 60_000m)));

        await Assert.That(result.Errors.Select(error => error.Code))
            .IsEquivalentTo([ErrorCode.YearNotSupported, ErrorCode.FillForwardMustStartWithJanuary], CollectionOrdering.Matching);
    }

    /// <summary>A step that nobody uses is lost. The attribute lets a compiler warn about it, and it is missing when the library is built without CONTRACTS_FULL.</summary>
    [Test]
    [Arguments(typeof(YearStep<NetToGross>), typeof(Calculation<NetToGross>))]
    [Arguments(typeof(Calculation<NetToGross>), typeof(Calculation<NetToGross>))]
    [Arguments(typeof(SalaryCalculatorExtensions), typeof(Calculation<NetToGross>))]
    [Arguments(typeof(MonthPlan), typeof(MonthPlan))]
    [Arguments(typeof(SalaryCalculationRequestBuilder), typeof(SalaryCalculationRequestBuilder))]
    public async Task Every_Step_Should_Be_Marked_As_Pure(Type type, Type next)
    {
        ArgumentNullException.ThrowIfNull(type);
        var steps = type.GetMethods().Where(method => method.ReturnType == next).ToArray();

        await Assert.That(steps).IsNotEmpty();
        await Assert.That(steps.Where(step => !step.IsDefined(typeof(PureAttribute), inherit: false)).Select(step => step.Name)).IsEmpty();
    }
}
