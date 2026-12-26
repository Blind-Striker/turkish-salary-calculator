namespace Turkish.HRSolutions.SalaryCalculator.Tests.Regression;

/// <summary>
/// Writes the recording that <see cref="RecordedAmountsTests"/> compares with. Read the difference before you commit it.
/// </summary>
[Explicit]
public sealed class AmountRecorder
{
    [Test]
    public async Task Record_Should_Write_Every_Group_When_Asked() => await RecordedAmounts.WriteAsync(AmountGroup.CalculateAll());
}
