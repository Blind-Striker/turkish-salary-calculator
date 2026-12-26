namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// Decides which settings have no effect for a year, an employee type and a calculation mode.
/// The rules are those of the form in the Angular project, but the minimum wage exemption also counts where it has an effect before 2022.
/// </summary>
internal static class CapabilityPolicy
{
    public static CapabilityInfo Resolve(EmployeeTypeConstant employeeType, YearParameter year, bool isPensioner, CalculationMode mode)
    {
        // Since 2022 the minimum wage exemption replaces AGI.
        var hasMinWageExemption = year.MinWageEmployeeTaxExemption;
        var hasAgi = employeeType.AgiApplicable && !hasMinWageExemption;

        // Before 2022 the same setting decides the tax support of 17103 and 27103, which is not for pensioners.
        var hasMinWageSetting = hasMinWageExemption || (employeeType.TaxMinWageBasedExemption && !isPensioner);

        var disabled = Disable(Capability.AgiSelection, !hasAgi)
                       | Disable(Capability.AgiCalculation, hasMinWageExemption)
                       | Disable(Capability.MinWageExemption, !hasMinWageSetting)
                       | Disable(Capability.EducationType, !employeeType.EmployerEducationIncomeTaxExemption)
                       | Disable(Capability.EmployerDiscount, isPensioner || !employeeType.EmployerDiscountApplicable)
                       | Disable(Capability.RnDDaysInput, !employeeType.ResearchAndDevelopmentTaxExemption)
                       | Disable(Capability.AgiIncludedInNet, !hasAgi || mode != CalculationMode.NetToGross);

        return new CapabilityInfo(disabled);
    }

    private static Capability Disable(Capability capability, bool condition) => condition ? capability : Capability.None;
}
