using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Domain.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Models;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using static Turkish.HRSolutions.SalaryCalculator.Domain.Services.CalculationFormulasDomainService;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Services;

/// <summary>
/// Calculates one month. The constructor computes once whatever does not depend on the gross salary, so that the search
/// for a gross salary repeats only the rest and allocates nothing.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly struct MonthCalculator
{
    private const int MaxSearchSteps = 100;
    private const decimal SearchTolerance = 0.0001m;

    /// <summary>The net salary is searched between a thirtieth and thirty times itself.</summary>
    private const decimal NetSearchFactor = 30m;

    private readonly EmployeeYearlyParameters _parameters;
    private readonly MonthlySalary _input;
    private readonly MinGrossWage _minGrossWage;
    private readonly decimal _cumulativeIncomeTaxBase;
    private readonly decimal _disabledIncomeTaxBase;

    /// <summary>The largest income tax exemption of the employee; zero when there is no exemption.</summary>
    private readonly decimal _incomeTaxExemptionLimit;

    /// <summary>The income tax of the minimum wage that the employer keeps, or null for other employee types and years.</summary>
    private readonly decimal? _employerMinWageIncomeTax;

    public MonthCalculator(in EmployeeYearlyParameters parameters, in MonthlySalary input, MinGrossWage minGrossWage, in RunningTotals previousMonths)
    {
        _parameters = parameters;
        _input = input;
        _minGrossWage = minGrossWage;
        _cumulativeIncomeTaxBase = previousMonths.IncomeTaxBase;
        _disabledIncomeTaxBase = CalcDisabledIncomeTaxBaseAmount(
            parameters.Year, parameters.DisabilityDegree, input.WorkedDays, parameters.Constants.MonthDayCount);

        if (!parameters.ApplyMinWageTaxExemption)
        {
            return;
        }

        if (parameters.Year.MinWageEmployeeTaxExemption)
        {
            _incomeTaxExemptionLimit = CalcMinWageIncomeTax(
                parameters.StandardEmployeeType, parameters.Constants.MonthDayCount, isPensioner: false, previousMonths.MinWageIncomeTaxBase);
        }
        else if (parameters.EmployeeType.TaxMinWageBasedExemption)
        {
            _employerMinWageIncomeTax = CalcMinWageIncomeTax(
                parameters.EmployeeType, input.WorkedDays, parameters.IsPensioner, cumulativeIncomeTaxBase: 0m);
        }
    }

    /// <summary>
    /// Calculates the month, or returns false when no gross salary gives the entered total cost.
    /// </summary>
    public bool TryCalculate(CalculationMode mode, out EmployeeFigures employee, out EmployerFigures employer)
    {
        var grossSalary = mode switch
        {
            CalculationMode.NetToGross => FindGrossFromNet(),
            CalculationMode.TotalToGross => FindGrossFromTotalCost(),
            CalculationMode.GrossToNet or _ => _input.Amount,
        };

        if (grossSalary is null)
        {
            employee = default;
            employer = default;
            return false;
        }

        // Nobody may earn less than the minimum wage.
        employee = CalculateEmployee(Math.Max(grossSalary.Value, _minGrossWage.Amount));
        employer = CalculateEmployer(employee);
        return true;
    }

    private EmployeeFigures CalculateEmployee(decimal grossSalary)
    {
        var year = _parameters.Year;
        var type = _parameters.EmployeeType;
        var constants = _parameters.Constants;
        var isPensioner = _parameters.IsPensioner;
        var workedDays = _input.WorkedDays;

        var gross = CalcGrossSalary(grossSalary, workedDays, constants.MonthDayCount);
        var sgkBase = CalcSgkBase(_minGrossWage, grossSalary, workedDays, constants.MonthDayCount);
        var sgk = CalcEmployeeSgkDeduction(constants, type, sgkBase, isPensioner);
        var unemployment = CalcEmployeeUnemploymentInsuranceDeduction(constants, type, sgkBase, isPensioner);

        var stampTax = CalcStampTax(constants, type, gross);
        var stampTaxExemption = CalcEmployeeStampTaxExemption(constants, type, year, _minGrossWage, stampTax, _parameters.ApplyMinWageTaxExemption);
        var employerStampTaxExemption = CalcEmployerStampTaxExemption(
            constants, type, year, _minGrossWage, stampTax, workedDays, _input.ResearchAndDevelopmentDays, stampTaxExemption);

        var incomeTaxBase = CalcIncomeTaxBase(gross, sgk, unemployment, _disabledIncomeTaxBase);
        var incomeTax = CalcEmployeeIncomeTax(type, year, _cumulativeIncomeTaxBase, incomeTaxBase);
        var incomeTaxExemption = incomeTax.Amount <= 0 ? 0m : Math.Min(incomeTax.Amount, _incomeTaxExemptionLimit);

        return new EmployeeFigures
        {
            FullMonthGrossSalary = grossSalary,
            GrossSalary = gross,
            SgkBase = sgkBase,
            SgkDeduction = sgk,
            UnemploymentInsuranceDeduction = unemployment,
            IncomeTaxBase = incomeTaxBase,
            IncomeTax = incomeTax,
            IncomeTaxExemption = incomeTaxExemption,
            StampTax = stampTax,
            StampTaxExemption = stampTaxExemption,
            EmployerStampTaxExemption = employerStampTaxExemption,
            AgiAmount = CalcAgi(year, _minGrossWage, type, _parameters.AgiRate, incomeTax.Amount, _parameters.IsAgiCalculationEnabled),
            NetSalary = CalcNetSalary(
                gross,
                sgk,
                unemployment,
                stampTax,
                stampTaxExemption,
                employerStampTaxExemption,
                incomeTax.Amount,
                incomeTaxExemption,
                year.MinWageEmployeeTaxExemption),
        };
    }

    private EmployerFigures CalculateEmployer(in EmployeeFigures employee)
    {
        var type = _parameters.EmployeeType;
        var constants = _parameters.Constants;
        var isPensioner = _parameters.IsPensioner;
        var workedDays = _input.WorkedDays;
        var rndDays = _input.ResearchAndDevelopmentDays;

        var sgk = CalcEmployerSgkDeduction(constants, type, employee.SgkBase, isPensioner);
        var unemployment = CalcEmployerUnemploymentInsuranceDeduction(constants, type, employee.SgkBase, isPensioner);

        return new EmployerFigures
        {
            EmployeeSgkExemption = CalcEmployeeSgkExemption(constants, type, _minGrossWage, workedDays, employee.SgkDeduction, isPensioner),
            EmployeeUnemploymentInsuranceExemption = CalcEmployeeUnemploymentInsuranceExemption(
                constants, type, _minGrossWage, workedDays, employee.UnemploymentInsuranceDeduction, isPensioner),
            StampTax = type.EmployerStampTaxApplicable
                ? employee.StampTax - (employee.EmployerStampTaxExemption + employee.StampTaxExemption)
                : 0m,
            SgkDeduction = sgk,
            SgkExemption = CalcEmployerSgkExemption(
                constants, type, _minGrossWage, workedDays, rndDays, employee.SgkBase, sgk, _parameters.ApplyEmployerDiscount5746, isPensioner),
            UnemploymentInsuranceDeduction = unemployment,
            UnemploymentInsuranceExemption = CalcEmployerUnemploymentInsuranceExemption(
                constants, type, _minGrossWage, workedDays, unemployment, isPensioner),
            IncomeTaxExemption = CalcEmployerIncomeTaxExemption(
                type, _parameters.EducationExemptionRate, workedDays, rndDays, employee, _employerMinWageIncomeTax),
        };
    }

    private decimal CalcMinWageIncomeTax(EmployeeTypeConstant employeeType, int workedDays, bool isPensioner, decimal cumulativeIncomeTaxBase)
    {
        var incomeTaxBase = CalcTaxBaseOfGivenGrossSalary(
            _parameters.Year,
            _minGrossWage,
            employeeType,
            _parameters.Constants,
            _minGrossWage.Amount,
            workedDays,
            _parameters.DisabilityDegree,
            isPensioner);

        return CalcEmployeeIncomeTax(employeeType, _parameters.Year, cumulativeIncomeTaxBase, incomeTaxBase).Amount;
    }

    private decimal? FindGrossFromNet()
    {
        // The entered net salary is for a full month; a partial month pays its share.
        var desiredNet = _input.Amount * (_input.WorkedDays / (decimal)_parameters.Constants.MonthDayCount);
        var left = desiredNet / NetSearchFactor;
        var right = desiredNet * NetSearchFactor;
        var middle = (left + right) / 2m;

        for (var i = 0; i < MaxSearchSteps; i++)
        {
            var employee = CalculateEmployee(middle);
            var net = _parameters.IsAgiIncludedInNet ? employee.NetSalary + employee.AgiAmount : employee.NetSalary;
            if (Math.Abs(net - desiredNet) < SearchTolerance)
            {
                return middle;
            }

            middle = Halve(net > desiredNet, middle, ref left, ref right);
        }

        // The net salary jumps over the entered amount, so the closest gross salary is the answer.
        return middle;
    }

    private decimal? FindGrossFromTotalCost()
    {
        var desiredTotalCost = _input.Amount;
        var left = 0m;
        var right = desiredTotalCost * 2;
        var middle = (left + right) / 2m;

        for (var i = 0; i < MaxSearchSteps; i++)
        {
            var employee = CalculateEmployee(middle);
            var totalCost = CalculateEmployer(employee).TotalCost(employee);
            if (Math.Abs(totalCost - desiredTotalCost) < SearchTolerance)
            {
                return middle;
            }

            middle = Halve(totalCost > desiredTotalCost, middle, ref left, ref right);
        }

        return null;
    }

    private static decimal Halve(bool isTooHigh, decimal middle, ref decimal left, ref decimal right)
    {
        if (isTooHigh)
        {
            right = middle;
        }
        else
        {
            left = middle;
        }

        return (left + right) / 2m;
    }
}
