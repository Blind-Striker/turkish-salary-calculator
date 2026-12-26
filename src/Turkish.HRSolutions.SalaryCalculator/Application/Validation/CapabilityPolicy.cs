using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// Decides which settings have no effect for a year, an employee type and a calculation mode.
/// The rules are those of the form in the Angular project.
/// </summary>
internal static class CapabilityPolicy
{
    public static CapabilityInfo Resolve(EmployeeTypeConstant employeeType, YearParameter year, bool isPensioner, CalculationMode mode)
    {
        // Since 2022 the minimum wage exemption replaces AGI.
        var hasMinWageExemption = year.MinWageEmployeeTaxExemption;
        var hasAgi = employeeType.AgiApplicable && !hasMinWageExemption;

        var disabled = Disable(Capability.AgiSelection, !hasAgi)
                       | Disable(Capability.AgiCalculation, hasMinWageExemption)
                       | Disable(Capability.MinWageExemption, !hasMinWageExemption)
                       | Disable(Capability.EducationType, !employeeType.EmployerEducationIncomeTaxExemption)
                       | Disable(Capability.EmployerDiscount, isPensioner || !employeeType.EmployerDiscountApplicable)
                       | Disable(Capability.RnDDaysInput, !employeeType.ResearchAndDevelopmentTaxExemption)
                       | Disable(Capability.AgiIncludedInNet, !hasAgi || mode != CalculationMode.NetToGross);

        return new CapabilityInfo(disabled);
    }

    private static Capability Disable(Capability capability, bool condition) => condition ? capability : Capability.None;
}
