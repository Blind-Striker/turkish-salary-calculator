namespace Turkish.HRSolutions.SalaryCalculator.Tests.Regression;

/// <summary>
/// Every amount of the payrolls of <see cref="Reference.EveryCombinationTests"/>, in all three directions, is the recorded one.
/// A change that should move no amount proves it here. When an amount should move, the difference of the file shows for which
/// years, types and directions it did.
/// </summary>
public sealed class RecordedAmountsTests
{
    [Test]
    public async Task No_Amount_Should_Move_Without_A_New_Recording()
    {
        var recorded = await RecordedAmounts.ReadAsync();
        var actual = AmountGroup.CalculateAll();

        await Assert.That(actual.Except(recorded).Concat(recorded.Except(actual))).IsEmpty();
    }
}
