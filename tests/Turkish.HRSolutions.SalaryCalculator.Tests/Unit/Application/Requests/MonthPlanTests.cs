using TUnit.Assertions.Enums;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Requests;

public sealed class MonthPlanTests
{
    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    public async Task From_Should_Hold_Until_December()
    {
        var months = MonthPlan.All(60_000m).From(MonthsOfYear.July, 75_000m).ToMonths().Value;

        await Assert.That(months.Select(month => month.Month)).IsEquivalentTo(MonthsOfYear.AllMonths, CollectionOrdering.Matching);
        await Assert.That(months.Take(6).Select(month => month.Salary)).ContainsOnly(salary => salary == 60_000m);
        await Assert.That(months.Skip(6).Select(month => month.Salary)).ContainsOnly(salary => salary == 75_000m);
    }

    [Test]
    public async Task Only_Should_Change_One_Month_And_Keep_Its_Salary()
    {
        var plan = MonthPlan.All(60_000m).Only(MonthsOfYear.March, workedDays: 20);

        await Assert.That(MonthOf(plan, MonthsOfYear.March)).IsEqualTo(new MonthlyInput(MonthsOfYear.March, 60_000m, workedDays: 20));
        await Assert.That(MonthOf(plan, MonthsOfYear.April)).IsEqualTo(new MonthlyInput(MonthsOfYear.April, 60_000m));
    }

    [Test]
    public async Task Only_Should_Win_Over_From_In_Either_Order()
    {
        var onlyFirst = MonthPlan.All(60_000m).Only(MonthsOfYear.July, 50_000m).From(MonthsOfYear.July, 75_000m);
        var fromFirst = MonthPlan.All(60_000m).From(MonthsOfYear.July, 75_000m).Only(MonthsOfYear.July, 50_000m);

        await Assert.That(MonthOf(onlyFirst, MonthsOfYear.July).Salary).IsEqualTo(50_000m);
        await Assert.That(MonthOf(fromFirst, MonthsOfYear.July).Salary).IsEqualTo(50_000m);
        await Assert.That(MonthOf(onlyFirst, MonthsOfYear.August).Salary).IsEqualTo(75_000m);
    }

    [Test]
    public async Task A_Plan_Should_Not_Change_When_Another_Is_Derived_From_It()
    {
        var ordinary = MonthPlan.All(60_000m);

        var raised = ordinary.From(MonthsOfYear.July, 75_000m).Only(MonthsOfYear.March, workedDays: 20);

        await Assert.That(ordinary.ToMonths().Value).IsEquivalentTo(MonthlyInput.Uniform(60_000m), CollectionOrdering.Matching);
        await Assert.That(raised).IsNotSameReferenceAs(ordinary);
    }

    [Test]
    public async Task Only_And_From_For_One_Month_Should_Both_Hold()
    {
        var plan = MonthPlan.All(60_000m).Only(MonthsOfYear.July, workedDays: 20).From(MonthsOfYear.July, 75_000m);

        await Assert.That(MonthOf(plan, MonthsOfYear.July)).IsEqualTo(new MonthlyInput(MonthsOfYear.July, 75_000m, workedDays: 20));
        await Assert.That(MonthOf(plan, MonthsOfYear.August)).IsEqualTo(new MonthlyInput(MonthsOfYear.August, 75_000m));
    }

    [Test]
    public async Task A_Plan_Should_Start_Work_In_July()
    {
        var embedded = SalaryParameters.Embedded;
        var fromJuly = embedded.FindEmployeeType(EmployeeTypeId.Standard)! with { Id = 42, FirstMonth = 202607 };
        var calculator = SalaryCalculatorBuilder.Create(embedded.WithConstants(embedded.Constants with { EmployeeTypes = [.. embedded.Constants.EmployeeTypes, fromJuly] }));

        var year = calculator.UseGrossToNet().ForYear(2026).WithEmployeeType(EmployeeTypeId.FromId(42)).Calculate(MonthPlan.All(0m).From(MonthsOfYear.July, 75_000m)).Value;

        await Assert.That(year.MonthlyBreakdowns.Take(6).Select(month => month.CalculatedGrossSalary)).ContainsOnly(gross => gross == 0m);
        await Assert.That(year.MonthlyBreakdowns.Skip(6).Select(month => month.CalculatedGrossSalary)).ContainsOnly(gross => gross == 75_000m);
    }

    [Test]
    public async Task RnD_Days_Should_Follow_The_Same_Rules()
    {
        var plan = MonthPlan.All(60_000m, rndDays: 1).Only(MonthsOfYear.March, rndDays: 3).From(MonthsOfYear.March, rndDays: 2);

        await Assert.That(plan.ToMonths().Value.Skip(1).Take(3).Select(month => month.RnDDays)).IsEquivalentTo([1, 3, 2], CollectionOrdering.Matching);
    }

    [Test]
    public async Task Too_Many_RnD_Days_Should_Be_An_Error()
    {
        var plan = MonthPlan.All(60_000m, rndDays: 25).Only(MonthsOfYear.March, workedDays: 20);

        var fluent = Calculator.UseGrossToNet().ForYear(2026).WithEmployeeType(EmployeeTypeId.RnD5746).Calculate(plan);
        var built = Calculator.Calculate(SalaryCalculationRequest.For(2026, CalculationMode.GrossToNet).WithEmployeeType(EmployeeTypeId.RnD5746).WithMonths(plan).Build());

        await Assert.That(fluent.Errors.Select(error => error.Code)).IsEquivalentTo([ErrorCode.RnDDaysExceedWorkedDays], CollectionOrdering.Matching);
        await Assert.That(built.Errors.Select(error => error.Code)).IsEquivalentTo([ErrorCode.RnDDaysExceedWorkedDays], CollectionOrdering.Matching);
    }

    [Test]
    public async Task A_Month_That_Is_Not_Set_Should_Be_An_Error_Beside_The_Others()
    {
        var plan = MonthPlan.All(60_000m).From(default, 75_000m);
        var request = SalaryCalculationRequest.For(1999, CalculationMode.GrossToNet).WithMonths(plan).Build();

        var fluent = Calculator.UseGrossToNet().ForYear(1999).Calculate(plan);
        var built = Calculator.Calculate(request);
        var corrected = Calculator.Calculate(request with { Year = 2026, Months = MonthlyInput.Uniform(60_000m) });

        await Assert.That(fluent.Errors.Select(error => error.Code)).IsEquivalentTo([ErrorCode.YearNotSupported, ErrorCode.InvalidMonthOrder], CollectionOrdering.Matching);
        await Assert.That(built.Errors.Select(error => error.Code)).IsEquivalentTo([ErrorCode.YearNotSupported, ErrorCode.InvalidMonthOrder], CollectionOrdering.Matching);
        await Assert.That(corrected.IsSuccess).IsTrue();
    }

    [Test]
    public async Task The_Last_Of_Two_Equal_Changes_Should_Count()
    {
        var plan = MonthPlan.All(60_000m).From(MonthsOfYear.July, 70_000m).From(MonthsOfYear.July, 75_000m);

        await Assert.That(MonthOf(plan, MonthsOfYear.July).Salary).IsEqualTo(75_000m);
    }

    [Test]
    public async Task A_Plan_Should_Give_The_Same_Months_As_FillForward()
    {
        var filled = MonthlyInput.FillForward((MonthsOfYear.January, 60_000m), (MonthsOfYear.July, 75_000m)).Value;

        await Assert.That(MonthPlan.All(60_000m).From(MonthsOfYear.July, 75_000m).ToMonths().Value).IsEquivalentTo(filled, CollectionOrdering.Matching);
    }

    private static MonthlyInput MonthOf(MonthPlan plan, MonthsOfYear month) => plan.ToMonths().Value[month.Number - 1];
}
