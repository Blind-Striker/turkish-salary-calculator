using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// The constants of the library with the employer rates of the Angular project, which knows one rate and one discount for
/// every year and no R&amp;D wage cap. The comparison with Angular then tests the formulas; the public calculators test the rates.
/// </summary>
internal sealed class AngularConstantsProvider : ICalculationConstantsProvider
{
    private static readonly CalculationConstantsProvider Library = CalculationConstantsProvider.Embedded;

    public CalculationConstant Constants { get; } = Library.Constants with
    {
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

    public IReadOnlyList<EmployeeTypeConstant> AllEmployeeTypes => Library.AllEmployeeTypes;

    public IReadOnlyList<EmployeeEducationTypeConstant> AllEducationTypes => Library.AllEducationTypes;

    public IReadOnlyList<AgiConstant> AllAgiOptions => Library.AllAgiOptions;

    public EmployeeTypeConstant? GetEmployeeType(EmployeeTypeId typeId) => Library.GetEmployeeType(typeId);

    public EmployeeTypeConstant? GetEmployeeType(int typeId) => Library.GetEmployeeType(typeId);

    public DisabilityConstant? GetDisability(DisabilityDegreeId degreeId) => Library.GetDisability(degreeId);

    public DisabilityConstant? GetDisability(int degree) => Library.GetDisability(degree);

    public EmployeeEducationTypeConstant? GetEducationType(EducationTypeId typeId) => Library.GetEducationType(typeId);

    public AgiConstant? GetAgi(int agiId) => Library.GetAgi(agiId);
}
