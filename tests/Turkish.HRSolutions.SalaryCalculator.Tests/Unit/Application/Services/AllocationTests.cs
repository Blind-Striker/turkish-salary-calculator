using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Application.Services;

/// <summary>
/// Guards ADR-0008: a calculation allocates its result and little else, also when it searches the gross wage.
/// </summary>
public sealed class AllocationTests
{
    /// <summary>The result of one year is about 6,200 bytes. One more object in the search would cost several times that.</summary>
    private const long BudgetInBytes = 6_500;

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
            RnD: RnDSettings.DoctorateOrFundamentalSciencesMasters());

        await Assert.That(AllocatedBytes(standard)).IsLessThanOrEqualTo(BudgetInBytes);
        await Assert.That(AllocatedBytes(researcher)).IsLessThanOrEqualTo(BudgetInBytes);
    }

    private static long AllocatedBytes(SalaryCalculationRequest request)
    {
        _ = Calculator.Calculate(request);

        var before = GC.GetAllocatedBytesForCurrentThread();
        _ = Calculator.Calculate(request);

        return GC.GetAllocatedBytesForCurrentThread() - before;
    }
}
