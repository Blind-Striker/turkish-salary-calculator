using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Domain.ValueObjects.Parameters;

public sealed class PayrollConstantsTests
{
    [Test]
    [Arguments(2016, 1, 0.205, 0.245, 0.05, 0.05)]
    [Arguments(2024, 8, 0.205, 0.245, 0.05, 0.05)]
    [Arguments(2024, 9, 0.2075, 0.2475, 0.05, 0.05)]
    [Arguments(2025, 1, 0.2075, 0.2475, 0.05, 0.05)]
    [Arguments(2025, 2, 0.2075, 0.2475, 0.05, 0.04)]
    [Arguments(2025, 12, 0.2075, 0.2475, 0.05, 0.04)]
    [Arguments(2026, 1, 0.2175, 0.2475, 0.05, 0.02)]
    [Arguments(2026, 12, 0.2175, 0.2475, 0.05, 0.02)]
    public async Task Embedded_Should_Have_The_Employer_Rates_Of_The_Law(int year, int month, decimal sgk, decimal sgdp, decimal manufacturing, decimal other)
    {
        // Law 5510, articles 30 and 81, as changed by laws 7524, 7538 and 7566; SGK Circular 2026/1.
        var employer = SalaryParameters.Embedded.Constants.CalculationConstants.FindEmployer(PayrollMonth.From(year, month))!;

        await Assert.That(employer.SgkDeductionRate).IsEqualTo(sgk);
        await Assert.That(employer.SgdpDeductionRate).IsEqualTo(sgdp);
        await Assert.That(employer.Discount(EmployerSector.Manufacturing)).IsEqualTo(manufacturing);
        await Assert.That(employer.Discount(EmployerSector.Other)).IsEqualTo(other);
    }

    [Test]
    [Arguments(2025, 7, null)]
    [Arguments(2025, 8, 40)]
    [Arguments(2026, 1, 40)]
    public async Task Embedded_Should_Cap_RnD_Wages_Since_August_2025(int year, int month, int? cap)
    {
        // Law 7555; Official Gazette 33007, 4 September 2025, for payments from 1 August 2025.
        await Assert.That(SalaryParameters.Embedded.Constants.CalculationConstants.FindEmployer(PayrollMonth.From(year, month))!.RnDWageCap).IsEqualTo(cap);
    }
}
