#if NET // GC.GetAllocatedBytesForCurrentThread is missing on .NET Framework, so this test stays on modern .NET.
namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Services;

/// <summary>
/// A calculation allocates its result and little else, also when it searches the gross wage.
/// </summary>
public sealed class AllocationTests
{
    /// <summary>The result of one year is about 5,800 bytes. One more object in the search would cost several times that.</summary>
    private const long BudgetInBytes = 6_000;

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    [Arguments(CalculationMode.GrossToNet)]
    [Arguments(CalculationMode.NetToGross)]
    [Arguments(CalculationMode.TotalToGross)]
    public async Task Calculate_Should_Allocate_Little_More_Than_The_Result(CalculationMode mode)
    {
        var standard = new SalaryCalculationRequest(mode, 2026, MonthlyInput.Uniform(60_000m));
        var researcher = new SalaryCalculationRequest(
            mode,
            2026,
            MonthlyInput.Uniform(150_000m, workedDays: 30, rndDays: 25),
            EmployeeTypeId.RnD5746,
            DisabilityDegreeId.Second,
            EmployerDiscount: EmployerSector.Other,
            RnD: RnDSettings.Doctorate());

        await Assert.That(AllocatedBytes(() => Calculator.Calculate(standard))).IsLessThanOrEqualTo(BudgetInBytes);
        await Assert.That(AllocatedBytes(() => Calculator.Calculate(researcher))).IsLessThanOrEqualTo(BudgetInBytes);
    }

    [Test]
    public async Task A_Chain_Should_Allocate_Nothing()
    {
        var bytes = AllocatedBytes(static () => Calculator.UseGrossToNet()
            .ForYear(2026)
            .WithEmployeeType(EmployeeTypeId.RnD5746)
            .WithEducation(EducationTypeId.Doctorate)
            .WithEmployerDiscount(EmployerSector.Other));

        await Assert.That(bytes).IsEqualTo(0);
    }

    /// <summary>
    /// The smallest of several measurements. A garbage collection in between, which another test can cause, counts memory that
    /// the thread had reserved and not used.
    /// </summary>
    private static long AllocatedBytes<T>(Func<T> act) => Enumerable.Range(0, 10).Min(_ =>
    {
        var before = GC.GetAllocatedBytesForCurrentThread();
        act();

        return GC.GetAllocatedBytesForCurrentThread() - before;
    });
}
#endif
