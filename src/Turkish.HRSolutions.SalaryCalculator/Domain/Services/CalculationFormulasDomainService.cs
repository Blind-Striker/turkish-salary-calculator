using Turkish.HRSolutions.SalaryCalculator.Domain.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Services;

internal static class CalculationFormulasDomainService
{
    public static decimal CalcGrossSalary(decimal grossSalary, int dayCount, int monthDayCount)
    {
        return grossSalary * dayCount / monthDayCount;
    }

    public static decimal CalcIncomeTaxBase(
        decimal calculatedGrossSalary,
        decimal employeeSgkDeduction,
        decimal employeeUnemploymentInsuranceDeduction,
        decimal employeeDisabledIncomeTaxBaseAmount = 0)
    {
        return calculatedGrossSalary - (employeeSgkDeduction + employeeUnemploymentInsuranceDeduction + employeeDisabledIncomeTaxBaseAmount);
    }

    public static decimal CalcSgkBase(MinGrossWage minGrossWage, decimal grossSalary, int workedDays, int monthDayCount)
    {
        return Math.Min(grossSalary, minGrossWage.SgkCeil) * workedDays / monthDayCount;
    }

    public static decimal CalcDisabledIncomeTaxBaseAmount(YearParameter yearParameter, int disabilityDegree, int workedDays, int monthDayCount)
    {
        foreach (var option in yearParameter.DisabledMonthlyIncomeTaxDiscountBases)
        {
            if (option.Degree == disabilityDegree)
            {
                return option.Amount * workedDays / monthDayCount;
            }
        }

        return 0m;
    }

    public static decimal CalcEmployeeSgkDeduction(CalculationConstant constants, EmployeeTypeConstant employeeType, decimal sgkBase, bool isPensioner = false)
    {
        if (!employeeType.SgkApplicable)
        {
            return 0;
        }

        var rate = isPensioner ? constants.Employee.SgdpDeductionRate : constants.Employee.SgkDeductionRate;

        return sgkBase * rate;
    }

    public static decimal CalcEmployeeSgkExemption(
        CalculationConstant constants,
        EmployeeTypeConstant employeeType,
        MinGrossWage minGrossWage,
        int workedDays,
        decimal employeeSgkDeduction,
        bool isPensioner = false)
    {
        decimal exemption = 0;
        if (!employeeType.SgkApplicable || isPensioner)
        {
            return exemption;
        }

        if (employeeType.SgkMinWageBasedExemption)
        {
            return minGrossWage.Amount * constants.Employee.SgkDeductionRate * workedDays / constants.MonthDayCount;
        }

        if (!employeeType.SgkMinWageBased17103Exemption)
        {
            return exemption;
        }

        var totalSgkRate = CalcTotalSgkRate(constants);
        exemption = minGrossWage.Amount / totalSgkRate * constants.Employee.SgkDeductionRate * workedDays / constants.MonthDayCount;
        return Math.Min(employeeSgkDeduction, exemption);
    }

    public static decimal CalcTotalSgkRate(CalculationConstant constants)
    {
        return constants.Employee.SgkDeductionRate + constants.Employee.UnemploymentInsuranceRate + constants.Employer.SgkDeductionRate +
               constants.Employer.UnemploymentInsuranceRate;
    }

    public static decimal CalcEmployeeUnemploymentInsuranceDeduction(CalculationConstant constants, EmployeeTypeConstant employeeType, decimal sgkBase, bool isPensioner = false)
    {
        if (!employeeType.UnemploymentInsuranceApplicable)
        {
            return 0;
        }

        var rate = isPensioner
            ? constants.Employee.PensionerUnemploymentInsuranceRate
            : constants.Employee.UnemploymentInsuranceRate;

        return sgkBase * rate;
    }

    public static decimal CalcStampTax(CalculationConstant constants, EmployeeTypeConstant employeeType, decimal grossSalary)
    {
        return !employeeType.StampTaxApplicable ? 0 : grossSalary * constants.StampTaxRate;
    }

    public static decimal CalcEmployerStampTaxExemption(
        CalculationConstant constants,
        EmployeeTypeConstant employeeType,
        YearParameter yearParameter,
        MinGrossWage minGrossWage,
        decimal stampTaxAmount,
        int workedDays,
        int researchAndDevelopmentWorkedDays,
        decimal employeeStampTaxExemptionAmount)
    {
        if (!employeeType.StampTaxApplicable)
        {
            return stampTaxAmount;
        }

        if (employeeType.ResearchAndDevelopmentTaxExemption)
        {
            return Math.Max(stampTaxAmount - employeeStampTaxExemptionAmount, 0) * (researchAndDevelopmentWorkedDays / (decimal)workedDays);
        }

        if (yearParameter.MinWageEmployeeTaxExemption || !employeeType.TaxMinWageBasedExemption)
        {
            return 0m;
        }

        var taxBase = CalcGrossSalary(minGrossWage.Amount, workedDays, constants.MonthDayCount);
        return CalcStampTax(constants, employeeType, taxBase);
    }

    public static decimal CalcEmployeeStampTaxExemption(
        CalculationConstant constants,
        EmployeeTypeConstant employeeType,
        YearParameter yearParameter,
        MinGrossWage minGrossWage,
        decimal stampTaxAmount,
        bool applyMinWageTaxExemption)
    {
        decimal exemption = 0;
        if (!applyMinWageTaxExemption || !yearParameter.MinWageEmployeeTaxExemption)
        {
            return exemption;
        }

        var minWageTaxBase = CalcGrossSalary(minGrossWage.Amount, constants.MonthDayCount, constants.MonthDayCount);
        exemption = CalcStampTax(constants, employeeType, minWageTaxBase);
        exemption = Math.Min(stampTaxAmount, exemption);

        return exemption;
    }

    public static decimal CalcEmployeeUnemploymentInsuranceExemption(
        CalculationConstant constants,
        EmployeeTypeConstant employeeType,
        MinGrossWage minGrossWage,
        int workedDays,
        decimal employeeUnemploymentInsuranceDeduction,
        bool isPensioner = false)
    {
        decimal exemption = 0;
        if (!employeeType.UnemploymentInsuranceApplicable || isPensioner)
        {
            return exemption;
        }

        if (employeeType.SgkMinWageBasedExemption)
        {
            return minGrossWage.Amount * constants.Employee.UnemploymentInsuranceRate * workedDays / constants.MonthDayCount;
        }

        if (!employeeType.SgkMinWageBased17103Exemption)
        {
            return exemption;
        }

        var totalSgkRate = CalcTotalSgkRate(constants);
        exemption = minGrossWage.Amount / totalSgkRate * constants.Employee.UnemploymentInsuranceRate * workedDays / constants.MonthDayCount;
        return Math.Min(employeeUnemploymentInsuranceDeduction, exemption);
    }

    /// <summary>
    /// Taxes <paramref name="incomeTaxBase"/> on top of the base that the earlier months of the year already used up.
    /// </summary>
    public static IncomeTaxResult CalcEmployeeIncomeTax(
        EmployeeTypeConstant employeeType,
        YearParameter yearParameter,
        decimal cumulativeIncomeTaxBase,
        decimal incomeTaxBase)
    {
        if (!employeeType.IncomeTaxApplicable || incomeTaxBase <= 0)
        {
            return default;
        }

        var slices = yearParameter.TaxSlices.AsSpan();
        var last = slices.Length - 1;
        var first = last;
        var tax = 0m;

        for (var i = 0; i < last; i++)
        {
            if (slices[i].Ceil is not { } ceil || cumulativeIncomeTaxBase >= ceil)
            {
                continue;
            }

            first = Math.Min(first, i);
            var excessAmount = cumulativeIncomeTaxBase + incomeTaxBase - ceil;
            if (excessAmount <= 0)
            {
                return new IncomeTaxResult(tax + (incomeTaxBase * slices[i].Rate), first, i - first + 1);
            }

            tax += (incomeTaxBase - excessAmount) * slices[i].Rate;
            cumulativeIncomeTaxBase = ceil;
            incomeTaxBase = excessAmount;
        }

        return new IncomeTaxResult(tax + (slices[last].Rate * incomeTaxBase), first, last - first + 1);
    }

    public static decimal CalcNetSalary(
        decimal grossSalary,
        decimal sgkDeduction,
        decimal employeeUnemploymentInsuranceDeduction,
        decimal stampTax,
        decimal employeeStampTaxExemption,
        decimal employerStampTaxExemption,
        decimal employeeIncomeTax,
        decimal employeeIncomeTaxExemption,
        bool minWageEmployeeTaxExemption
    )
    {
        var stampTaxExemption = employeeStampTaxExemption + (minWageEmployeeTaxExemption ? employerStampTaxExemption : 0);
        return grossSalary + stampTaxExemption + employeeIncomeTaxExemption - (sgkDeduction + employeeUnemploymentInsuranceDeduction + stampTax + employeeIncomeTax);
    }

    public static decimal CalcEmployerSgkDeduction(CalculationConstant constants, EmployeeTypeConstant employeeType, decimal sgkBase, bool isPensioner = false)
    {
        if (!employeeType.EmployerSgkApplicable)
        {
            return 0;
        }

        var rate = isPensioner ? constants.Employer.SgdpDeductionRate : constants.Employer.SgkDeductionRate;

        return sgkBase * rate;
    }

    public static decimal CalcEmployerSgkExemption(
        CalculationConstant constants,
        EmployeeTypeConstant employeeType,
        MinGrossWage minGrossWage,
        int workedDays,
        int researchAndDevelopmentWorkedDays,
        decimal sgkBase,
        decimal employerSgkDeduction,
        bool applyEmployerDiscount5746,
        bool isPensioner = false)
    {
        decimal exemption = 0;
        if (!employeeType.EmployerSgkApplicable || isPensioner)
        {
            return exemption;
        }

        if (applyEmployerDiscount5746 && employeeType.EmployerSgkDiscount5746Applicable)
        {
            exemption += sgkBase * constants.Employer.EmployerDiscount5746;
        }

        if (employeeType.Employer5746AdditionalDiscountApplicable)
        {
            if (applyEmployerDiscount5746 && employeeType.EmployerSgkDiscount5746Applicable)
            {
                exemption += sgkBase
                             * (researchAndDevelopmentWorkedDays / (decimal)workedDays)
                             * (constants.Employer.SgkDeductionRate - constants.Employer.EmployerDiscount5746)
                             * constants.Employer.Sgk5746AdditionalDiscount;
            }
            else
            {
                exemption += sgkBase * (researchAndDevelopmentWorkedDays / (decimal)workedDays) *
                             constants.Employer.SgkDeductionRate * constants.Employer.Sgk5746AdditionalDiscount;
            }
        }
        else if (employeeType.SgkMinWageBasedExemption)
        {
            var minWageSgkBase = CalcGrossSalary(minGrossWage.Amount, workedDays, constants.MonthDayCount);
            exemption = CalcEmployerSgkDeduction(constants, employeeType, minWageSgkBase, isPensioner);
        }
        else if (employeeType.SgkMinWageBased17103Exemption)
        {
            var totalSgkRate = CalcTotalSgkRate(constants);
            var minWageSgkBase = CalcGrossSalary(minGrossWage.Amount / totalSgkRate, workedDays, constants.MonthDayCount);
            exemption = CalcEmployerSgkDeduction(constants, employeeType, minWageSgkBase, isPensioner);
            exemption = Math.Min(employerSgkDeduction, exemption);
        }
        else if (employeeType.EmployerSgkShareTotalExemption)
        {
            exemption += employerSgkDeduction;
        }

        return exemption;
    }

    public static decimal CalcEmployerUnemploymentInsuranceDeduction(CalculationConstant constants, EmployeeTypeConstant employeeType, decimal sgkBase, bool isPensioner = false)
    {
        if (!employeeType.EmployerUnemploymentInsuranceApplicable)
        {
            return 0;
        }

        var rate = isPensioner
            ? constants.Employer.PensionerUnemploymentInsuranceRate
            : constants.Employer.UnemploymentInsuranceRate;

        return sgkBase * rate;
    }

    public static decimal CalcEmployerUnemploymentInsuranceExemption(
        CalculationConstant constants,
        EmployeeTypeConstant employeeType,
        MinGrossWage minGrossWage,
        int workedDays,
        decimal employerUnemploymentInsuranceDeduction,
        bool isPensioner = false)
    {
        decimal exemption = 0;
        if (!employeeType.EmployerUnemploymentInsuranceApplicable || isPensioner)
        {
            return exemption;
        }

        if (employeeType.SgkMinWageBasedExemption)
        {
            return minGrossWage.Amount * constants.Employer.UnemploymentInsuranceRate * workedDays / constants.MonthDayCount;
        }

        if (!employeeType.SgkMinWageBased17103Exemption)
        {
            return exemption;
        }

        var totalSgkRate = CalcTotalSgkRate(constants);
        exemption = minGrossWage.Amount / totalSgkRate * constants.Employer.UnemploymentInsuranceRate * workedDays / constants.MonthDayCount;
        return Math.Min(employerUnemploymentInsuranceDeduction, exemption);
    }

    public static decimal CalcAgi(
        YearParameter yearParameter,
        MinGrossWage minGrossWage,
        EmployeeTypeConstant employeeType,
        decimal agiRate,
        decimal employeeTax,
        bool isAgiCalculationEnabled = false)
    {
        if (!isAgiCalculationEnabled || !employeeType.AgiApplicable || yearParameter.MinWageEmployeeTaxExemption)
        {
            return 0;
        }

        var agi = minGrossWage.Amount * agiRate * yearParameter.TaxSlices[0].Rate;

        return Math.Min(agi, employeeTax);
    }

    /// <param name="employeeType">The employee type.</param>
    /// <param name="educationExemptionRate">The share that law 5746 exempts for the education of the employee.</param>
    /// <param name="workedDays">The worked days of the month.</param>
    /// <param name="researchAndDevelopmentWorkedDays">The R&amp;D days of the month.</param>
    /// <param name="employee">The employee side of the month.</param>
    /// <param name="minWageIncomeTax">The income tax of the minimum wage when the state pays it for this employee type, otherwise null.</param>
    public static decimal CalcEmployerIncomeTaxExemption(
        EmployeeTypeConstant employeeType,
        decimal educationExemptionRate,
        int workedDays,
        int researchAndDevelopmentWorkedDays,
        in EmployeeFigures employee,
        decimal? minWageIncomeTax)
    {
        var incomeTax = employee.IncomeTax.Amount;
        if (!employeeType.EmployerIncomeTaxApplicable)
        {
            return incomeTax;
        }

        if (employeeType.EmployerEducationIncomeTaxExemption)
        {
            var baseTaxAmount = incomeTax - employee.AgiAmount - employee.IncomeTaxExemption;
            return educationExemptionRate * baseTaxAmount * (researchAndDevelopmentWorkedDays / (decimal)workedDays);
        }

        if (employeeType.ResearchAndDevelopmentTaxExemption)
        {
            var baseTaxAmount = incomeTax - employee.AgiAmount - employee.IncomeTaxExemption;
            return baseTaxAmount * (researchAndDevelopmentWorkedDays / (decimal)workedDays);
        }

        // AGI is paid out of the tax first, so only the rest can be exempt.
        var taxAfterAgi = incomeTax - employee.AgiAmount;
        return minWageIncomeTax is null || taxAfterAgi <= 0m
            ? 0m
            : Math.Min(taxAfterAgi, Math.Max(minWageIncomeTax.Value - employee.AgiAmount, 0m));
    }

    public static decimal CalcTaxBaseOfGivenGrossSalary(
        YearParameter yearParameter,
        MinGrossWage minGrossWage,
        EmployeeTypeConstant employeeType,
        CalculationConstant constants,
        decimal grossSalary,
        int workedDays,
        int disabilityDegree,
        bool isPensioner = false
    )
    {
        var taxBase = CalcGrossSalary(grossSalary, workedDays, constants.MonthDayCount);
        var sgkBase = CalcSgkBase(minGrossWage, grossSalary, workedDays, constants.MonthDayCount);
        var employeeSgkDeduction = CalcEmployeeSgkDeduction(constants, employeeType, sgkBase, isPensioner);
        var employeeUnemploymentInsuranceDeduction = CalcEmployeeUnemploymentInsuranceDeduction(constants, employeeType, sgkBase, isPensioner);
        var employeeDisabledIncomeTaxBaseAmount = CalcDisabledIncomeTaxBaseAmount(yearParameter, disabilityDegree, workedDays, constants.MonthDayCount);

        // final: calcIncomeTaxBase
        return CalcIncomeTaxBase(taxBase, employeeSgkDeduction, employeeUnemploymentInsuranceDeduction, employeeDisabledIncomeTaxBaseAmount);
    }
}
