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

    /// <summary>The gross salary is searched between a thirtieth and thirty times the net salary.</summary>
    private const decimal NetSearchFactor = 30m;

    private const int MaxEstimates = 5;

    /// <summary>Above this the products in an estimate could overflow; the plain search is enough there.</summary>
    private const decimal LargestEstimatedSalary = 1_000_000_000_000m;

    private readonly EmployeeYearlyParameters _parameters;
    private readonly MonthlySalary _input;
    private readonly MinGrossWage _minGrossWage;
    private readonly EmployerConstant _employer;
    private readonly decimal _cumulativeIncomeTaxBase;
    private readonly decimal _disabledIncomeTaxBase;
    private readonly decimal _educationExemptionRate;

    /// <summary>The share of the wage that is free of tax for the employee; zero for everybody after January 2021.</summary>
    private readonly decimal _taxFreeShare;

    /// <summary>The R&amp;D days whose taxes the employer keeps.</summary>
    private readonly int _taxIncentiveDays;

    /// <summary>The net wage, AGI included, below which AGI makes up the difference, or null when the rule does not apply.</summary>
    private readonly decimal? _netWageFloor;

    /// <summary>The monthly R&amp;D wage up to which taxes are left to the employer, or null without a limit.</summary>
    private readonly decimal? _rndWageCap;

    /// <summary>The largest income tax exemption of the employee; zero when there is no exemption.</summary>
    private readonly decimal _incomeTaxExemptionLimit;

    /// <summary>The income tax of the minimum wage that the employer keeps, or null for other employee types and years.</summary>
    private readonly decimal? _employerMinWageIncomeTax;

    public MonthCalculator(in EmployeeYearlyParameters parameters, in MonthlySalary input, int payrollMonth, MinGrossWage minGrossWage, EmployerConstant employer, in RunningTotals previousMonths)
    {
        _parameters = parameters;
        _input = input;
        _minGrossWage = minGrossWage;
        _employer = employer;
        _cumulativeIncomeTaxBase = previousMonths.IncomeTaxBase;
        _disabledIncomeTaxBase = CalcDisabledIncomeTaxBaseAmount(
            parameters.Year, parameters.DisabilityDegree, input.WorkedDays, parameters.Constants.MonthDayCount);
        _educationExemptionRate = parameters.EducationType?.RateIn(payrollMonth) ?? 0m;
        _taxIncentiveDays = input.ResearchAndDevelopmentDays;

        if (parameters.EmployeeType is { ResearchAndDevelopmentTaxExemption: true, EmployerEducationIncomeTaxExemption: false }
            && payrollMonth <= parameters.Constants.TeknokentWagesExemptUntil)
        {
            _taxFreeShare = input.ResearchAndDevelopmentDays / (decimal)input.WorkedDays;
            _taxIncentiveDays = 0;
        }

        if (parameters.IsAgiCalculationEnabled
            && !parameters.Year.MinWageEmployeeTaxExemption
            && input.WorkedDays == parameters.Constants.MonthDayCount
            && parameters.Constants.FindAdditionalAgi(payrollMonth) is { } additionalAgi)
        {
            _netWageFloor = additionalAgi.NetWageFloor ?? CalcNetMinimumWage(parameters, minGrossWage);
        }

        if (parameters.EmployeeType.ResearchAndDevelopmentTaxExemption && employer.RnDWageCap is { } cap && input.ResearchAndDevelopmentDays > 0)
        {
            _rndWageCap = cap * minGrossWage.Amount;
        }

        if (!parameters.ApplyMinWageTaxExemption)
        {
            return;
        }

        if (parameters.Year.MinWageEmployeeTaxExemption)
        {
            // The law takes the minimum wage after the premiums of a standard employee, for everybody: no disability deduction,
            // no pensioner's premium and a full month even when fewer days were worked (Income Tax Communiqué 319, articles 5 and 6).
            _incomeTaxExemptionLimit = CalcMinWageIncomeTax(
                parameters.StandardEmployeeType, parameters.Constants.MonthDayCount, disabledIncomeTaxBase: 0m, isPensioner: false, previousMonths.MinWageIncomeTaxBase);
        }
        else if (parameters.EmployeeType.TaxMinWageBasedExemption && !parameters.IsPensioner)
        {
            _employerMinWageIncomeTax = CalcMinWageIncomeTax(
                parameters.EmployeeType, input.WorkedDays, _disabledIncomeTaxBase, parameters.IsPensioner, cumulativeIncomeTaxBase: 0m);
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

        var stampTax = CalcStampTax(constants, type, _taxFreeShare == 0m ? gross : gross * (1m - _taxFreeShare));
        var stampTaxExemption = CalcEmployeeStampTaxExemption(constants, type, year, _minGrossWage, stampTax, _parameters.ApplyMinWageTaxExemption);
        var employerStampTaxExemption = CalcEmployerStampTaxExemption(
            constants, type, year, _minGrossWage, StampTaxWithIncentive(gross, stampTax), workedDays, _taxIncentiveDays, stampTaxExemption, isPensioner);

        var incomeTaxBase = _taxFreeShare == 0m
            ? CalcIncomeTaxBase(gross, sgk, unemployment, _disabledIncomeTaxBase)
            : Math.Max((CalcIncomeTaxBase(gross, sgk, unemployment) * (1m - _taxFreeShare)) - _disabledIncomeTaxBase, 0m);
        var incomeTax = CalcEmployeeIncomeTax(type, year, _cumulativeIncomeTaxBase, incomeTaxBase);
        var incomeTaxExemption = incomeTax.Amount <= 0 ? 0m : Math.Min(incomeTax.Amount, _incomeTaxExemptionLimit);
        var netSalary = CalcNetSalary(
            gross,
            sgk,
            unemployment,
            stampTax,
            stampTaxExemption,
            employerStampTaxExemption,
            incomeTax.Amount,
            incomeTaxExemption,
            year.MinWageEmployeeTaxExemption);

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
            AgiAmount = WithAdditionalAgi(
                CalcAgi(year, _minGrossWage, type, _parameters.AgiRate, incomeTax.Amount, _parameters.IsAgiCalculationEnabled), netSalary, incomeTax.Amount),
            NetSalary = netSalary,
        };
    }

    private EmployerFigures CalculateEmployer(in EmployeeFigures employee)
    {
        var type = _parameters.EmployeeType;
        var constants = _parameters.Constants;
        var isPensioner = _parameters.IsPensioner;
        var workedDays = _input.WorkedDays;
        var rndDays = _input.ResearchAndDevelopmentDays;

        var sgk = CalcEmployerSgkDeduction(_employer, type, employee.SgkBase, isPensioner);
        var unemployment = CalcEmployerUnemploymentInsuranceDeduction(_employer, type, employee.SgkBase, isPensioner);

        return new EmployerFigures
        {
            EmployeeSgkExemption = CalcEmployeeSgkExemption(constants, _employer, type, _minGrossWage, workedDays, employee.SgkDeduction, isPensioner),
            EmployeeUnemploymentInsuranceExemption = CalcEmployeeUnemploymentInsuranceExemption(
                constants, _employer, type, _minGrossWage, workedDays, employee.UnemploymentInsuranceDeduction, isPensioner),
            StampTax = type.EmployerStampTaxApplicable
                ? employee.StampTax - (employee.EmployerStampTaxExemption + employee.StampTaxExemption)
                : 0m,
            SgkDeduction = sgk,
            SgkExemption = CalcEmployerSgkExemption(
                constants, _employer, type, _minGrossWage, workedDays, rndDays, employee.SgkBase, sgk, _parameters.DiscountSector, isPensioner),
            UnemploymentInsuranceDeduction = unemployment,
            UnemploymentInsuranceExemption = CalcEmployerUnemploymentInsuranceExemption(
                constants, _employer, type, _minGrossWage, workedDays, unemployment, isPensioner),
            IncomeTaxExemption = CalcEmployerIncomeTaxExemption(
                type, _educationExemptionRate, workedDays, _taxIncentiveDays, employee, IncomeTaxIncentiveLimit(employee), _employerMinWageIncomeTax),
        };
    }

    /// <summary>
    /// Adds what is missing to the net minimum wage when the tax brackets push the net wage below it (Income Tax Communiqués
    /// 294, 299 and 303). The library knows no premiums, so it cannot leave out a drop that a premium caused (303, article 14(7)).
    /// </summary>
    private decimal WithAdditionalAgi(decimal agi, decimal netSalary, decimal incomeTax)
        => netSalary + agi < _netWageFloor
            ? Math.Min(_netWageFloor.Value - netSalary, incomeTax)
            : agi;

    /// <summary>
    /// The net wage of an unmarried employee without children who earns the minimum wage, in the lowest bracket and with AGI.
    /// </summary>
    private static decimal CalcNetMinimumWage(in EmployeeYearlyParameters parameters, MinGrossWage minGrossWage)
    {
        var constants = parameters.Constants;
        var type = parameters.StandardEmployeeType;
        var lowestRate = parameters.Year.TaxSlices[0].Rate;
        var incomeTaxBase = CalcTaxBaseOfGivenGrossSalary(
            minGrossWage, type, constants, minGrossWage.Amount, constants.MonthDayCount, disabledIncomeTaxBase: 0m, isPensioner: false);

        return incomeTaxBase - CalcStampTax(constants, type, minGrossWage.Amount) - (incomeTaxBase * lowestRate) + (minGrossWage.Amount * parameters.BasicAgiRate * lowestRate);
    }

    /// <summary>
    /// The stamp tax on which the R&amp;D share is taken. The wage of the R&amp;D days counts up to the cap; the share comes later,
    /// so the cap is divided by it here.
    /// </summary>
    private decimal StampTaxWithIncentive(decimal gross, decimal stampTax)
    {
        var limit = _rndWageCap * _input.WorkedDays / _input.ResearchAndDevelopmentDays;

        return gross > limit ? CalcStampTax(_parameters.Constants, _parameters.EmployeeType, limit.Value) : stampTax;
    }

    /// <summary>
    /// The most that the income tax incentive can be: the tax on the cap, on top of the earlier months, without the minimum
    /// wage exemption (Income Tax Communiqué 331, article 3(2)). Null when the tax base stays below the cap.
    /// </summary>
    private decimal? IncomeTaxIncentiveLimit(in EmployeeFigures employee)
        => employee.IncomeTaxBase > _rndWageCap
            ? CalcEmployeeIncomeTax(_parameters.EmployeeType, _parameters.Year, _cumulativeIncomeTaxBase, _rndWageCap.Value).Amount - employee.IncomeTaxExemption
            : null;

    private decimal CalcMinWageIncomeTax(EmployeeTypeConstant employeeType, int workedDays, decimal disabledIncomeTaxBase, bool isPensioner, decimal cumulativeIncomeTaxBase)
    {
        var incomeTaxBase = CalcTaxBaseOfGivenGrossSalary(
            _minGrossWage,
            employeeType,
            _parameters.Constants,
            _minGrossWage.Amount,
            workedDays,
            disabledIncomeTaxBase,
            isPensioner);

        return CalcEmployeeIncomeTax(employeeType, _parameters.Year, cumulativeIncomeTaxBase, incomeTaxBase).Amount;
    }

    private decimal? FindGrossFromNet()
    {
        // The additional AGI pays the same net wage for a range of salaries. The lowest one of them is the minimum wage.
        if (_netWageFloor is not null && _parameters.IsAgiIncludedInNet)
        {
            var minimum = CalculateEmployee(_minGrossWage.Amount);
            if (minimum.NetSalary + minimum.AgiAmount > _input.Amount - SearchTolerance)
            {
                return _minGrossWage.Amount;
            }
        }

        // The entered net salary is for a full month; a partial month pays its share.
        var desiredNet = _input.Amount * (_input.WorkedDays / (decimal)_parameters.Constants.MonthDayCount);
        var left = desiredNet / NetSearchFactor;
        var right = _input.Amount * NetSearchFactor;

        // The net salary can jump over the entered amount. Then the closest gross salary is the answer.
        return Search(desiredNet, left, right, isTotalCost: false, out _);
    }

    private decimal? FindGrossFromTotalCost()
    {
        // The cost belongs to the worked days, but the gross salary to a full month.
        var right = _input.Amount * 2 * _parameters.Constants.MonthDayCount / _input.WorkedDays;
        var gross = Search(_input.Amount, left: 0m, right, isTotalCost: true, out var isFound);

        return isFound ? gross : null;
    }

    /// <summary>The net salary or the total cost that a gross salary for a full month gives.</summary>
    private decimal AmountAt(decimal grossSalary, bool isTotalCost)
    {
        var employee = CalculateEmployee(grossSalary);
        if (isTotalCost)
        {
            return CalculateEmployer(employee).TotalCost(employee);
        }

        return _parameters.IsAgiIncludedInNet ? employee.NetSalary + employee.AgiAmount : employee.NetSalary;
    }

    /// <summary>
    /// Halves the range until the middle gives the desired amount. <see cref="SkipAhead"/> takes most of the steps without a
    /// calculation.
    /// </summary>
    private decimal Search(decimal desired, decimal left, decimal right, bool isTotalCost, out bool isFound)
    {
        var firstStep = SkipAhead(desired, isTotalCost, ref left, ref right);
        var middle = (left + right) / 2m;

        for (var step = firstStep; step < MaxSearchSteps; step++)
        {
            var amount = AmountAt(middle, isTotalCost);
            if (Math.Abs(amount - desired) < SearchTolerance)
            {
                isFound = true;
                return middle;
            }

            middle = Halve(amount > desired, middle, ref left, ref right);
        }

        isFound = false;
        return middle;
    }

    /// <summary>
    /// Estimates the answer, walks the halving steps towards it and returns how many it took. The estimate only says where each
    /// step turns. With the rates of the law a higher gross salary never pays or costs less, so when both ends of the last range
    /// lie on their side of the desired amount, every step before turned right. Otherwise the range stays as it was.
    /// With other parameters several gross salaries can give the desired amount, and this may lead to another one of them.
    /// </summary>
    private int SkipAhead(decimal desired, bool isTotalCost, ref decimal left, ref decimal right)
    {
        if (right > LargestEstimatedSalary)
        {
            return 0;
        }

        var estimate = Estimate(desired, start: isTotalCost ? right / 2m : _input.Amount, highest: right, isTotalCost);

        // Near the estimate a step could turn either way, or be the answer. The search takes over there.
        var margin = 4m * SearchTolerance * _parameters.Constants.MonthDayCount / _input.WorkedDays;
        var lower = left;
        var upper = right;
        var middle = (lower + upper) / 2m;
        var steps = 0;

        while (steps < MaxSearchSteps && Math.Abs(middle - estimate) > margin)
        {
            middle = Halve(middle > estimate, middle, ref lower, ref upper);
            steps++;
        }

        // An answer below the minimum wage is raised to it and misses the desired amount. The plain search may know a better one.
        if (upper < _minGrossWage.Amount)
        {
            return 0;
        }

        if (AmountAt(lower, isTotalCost) >= desired - SearchTolerance || AmountAt(upper, isTotalCost) <= desired + SearchTolerance)
        {
            return 0;
        }

        left = lower;
        right = upper;
        return steps;
    }

    /// <summary>
    /// Follows the line through the last two points. The amounts are straight lines between the brackets, so few steps are enough.
    /// </summary>
    private decimal Estimate(decimal desired, decimal start, decimal highest, bool isTotalCost)
    {
        var previous = 0m;
        var previousAmount = AmountAt(previous, isTotalCost);
        var estimate = start;

        for (var i = 0; i < MaxEstimates; i++)
        {
            var amount = AmountAt(estimate, isTotalCost);
            if (Math.Abs(amount - desired) < SearchTolerance || Math.Abs(amount - previousAmount) < SearchTolerance)
            {
                break;
            }

            var next = Math.Clamp(estimate + ((desired - amount) * (estimate - previous) / (amount - previousAmount)), 0m, highest);
            previous = estimate;
            previousAmount = amount;
            estimate = next;
        }

        return estimate;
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
