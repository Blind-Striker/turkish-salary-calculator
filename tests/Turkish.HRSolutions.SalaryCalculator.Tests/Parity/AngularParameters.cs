using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// The parameters of the library as the Angular project knows them: one employer rate and one discount for every year, no R&amp;D
/// wage cap, no additional AGI, 80 % AGI for three children, taxes of R&amp;D days always kept by the employer, and every
/// employee type in every year. The comparison with Angular then tests the formulas; the law and the public calculators test the rest.
/// </summary>
internal static class AngularParameters
{
    private static readonly PayrollConstants Library = SalaryParameters.Embedded.Constants;

    public static SalaryParameters Value { get; } = SalaryParameters.Embedded.WithConstants(new PayrollConstants(
        Library.CalculationConstants with
        {
            AdditionalAgi = [],
            TeknokentWagesExemptUntil = null,
            Employer =
            [
                new EmployerConstant(
                    StartYear: 2016,
                    StartMonth: 1,
                    SgkDeductionRate: 0.205m,
                    SgdpDeductionRate: 0.245m,
                    ManufacturingDiscount: 0.05m,
                    OtherSectorsDiscount: 0.05m,
                    UnemploymentInsuranceRate: 0.02m,
                    PensionerUnemploymentInsuranceRate: 0m,
                    Sgk5746AdditionalDiscount: 0.5m,
                    RnDWageCap: null),
            ],
        },
        [.. Library.EducationTypes.Select(static type => type with { ExemptionRateBeforeMarch2016 = type.ExemptionRate })],
        Library.DisabilityOptions,
        [.. Library.EmployeeTypes.Select(static type => type with { FirstMonth = null, LastMonth = null, MinWorkedDays = 0 })],
        [.. Library.AgiOptions.Select(static option => option is { Type: SpouseStatus.UnemployedKey, Children: 3 } ? option with { Rate = 0.8m } : option)]));
}
