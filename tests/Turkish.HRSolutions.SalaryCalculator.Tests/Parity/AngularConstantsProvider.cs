using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// The constants of the library as the Angular project knows them: one employer rate and one discount for every year, no R&amp;D
/// wage cap, no additional AGI, 80 % AGI for three children, taxes of R&amp;D days always kept by the employer, and every
/// employee type in every year. The comparison with Angular then tests the formulas; the law and the public calculators test the rest.
/// </summary>
internal sealed class AngularConstantsProvider : ICalculationConstantsProvider
{
    private static readonly CalculationConstantsProvider Library = CalculationConstantsProvider.Embedded;

    public CalculationConstant Constants { get; } = Library.Constants with
    {
        AdditionalAgiFrom = null,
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
    };

    public IReadOnlyList<EmployeeTypeConstant> AllEmployeeTypes { get; } =
        [.. Library.AllEmployeeTypes.Select(static type => type with { FirstMonth = null, LastMonth = null, MinWorkedDays = 0 })];

    public IReadOnlyList<EmployeeEducationTypeConstant> AllEducationTypes { get; } =
        [.. Library.AllEducationTypes.Select(static type => type with { ExemptionRateBeforeMarch2016 = type.ExemptionRate })];

    public IReadOnlyList<AgiConstant> AllAgiOptions { get; } =
        [.. Library.AllAgiOptions.Select(static option => option is { Type: SpouseStatus.UnemployedKey, Children: 3 } ? option with { Rate = 0.8m } : option)];

    public EmployeeTypeConstant? GetEmployeeType(EmployeeTypeId typeId) => GetEmployeeType(typeId.Value);

    public EmployeeTypeConstant? GetEmployeeType(int typeId) => AllEmployeeTypes.FirstOrDefault(type => type.Id == typeId);

    public DisabilityConstant? GetDisability(DisabilityDegreeId degreeId) => Library.GetDisability(degreeId);

    public DisabilityConstant? GetDisability(int degree) => Library.GetDisability(degree);

    public EmployeeEducationTypeConstant? GetEducationType(EducationTypeId typeId) => AllEducationTypes.FirstOrDefault(type => type.Id == typeId.Value);

    public AgiConstant? GetAgi(int agiId) => AllAgiOptions.FirstOrDefault(option => option.Id == agiId);
}
