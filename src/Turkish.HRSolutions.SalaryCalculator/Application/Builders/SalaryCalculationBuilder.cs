using Turkish.HRSolutions.SalaryCalculator.Application.Builders.Internal;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Builders;

/// <summary>
/// Collects the settings of a calculation step by step. The three entry points (<c>UseGrossToNet</c>, <c>UseNetToGross</c>
/// and <c>UseTotalToGross</c>) share it and differ only in what the entered salary means.
/// </summary>
/// <typeparam name="TBuilder">The builder of the entry point, so that a chain of calls keeps its type.</typeparam>
public abstract class SalaryCalculationBuilder<TBuilder>
    where TBuilder : SalaryCalculationBuilder<TBuilder>
{
    private readonly ISalaryCalculator _calculator;
    private readonly CalculationMode _mode;
    private int _year;
    private EmployeeTypeId _employeeType = EmployeeTypeId.Standard;
    private DisabilityDegreeId _disability = DisabilityDegreeId.None;
    private bool _isPensioner;
    private bool _applyMinWageExemption = true;
    private EmployerSector? _employerDiscount;
    private AgiSettings? _agi;
    private RnDSettings? _rnd;

    private protected SalaryCalculationBuilder(ISalaryCalculator calculator, CalculationMode mode)
    {
        _calculator = calculator;
        _mode = mode;
    }

    private protected bool IsAgiIncludedInNet { get; set; }

    private TBuilder This => (TBuilder)this;

    /// <summary>Sets the calendar year, which selects the minimum wage, the tax brackets and the ceilings. Required.</summary>
    /// <param name="year">The calendar year, 2016 or later.</param>
    public TBuilder ForYear(int year)
    {
        _year = year;
        return This;
    }

    /// <summary>Sets the employee type, which decides the premiums, taxes and incentives that apply. Default: standard employee.</summary>
    /// <param name="type">The employee type.</param>
    public TBuilder WithEmployeeType(EmployeeTypeId type)
    {
        _employeeType = type;
        return This;
    }

    /// <summary>Sets the disability degree, which lowers the income tax base by a fixed monthly amount. Default: none.</summary>
    /// <param name="degree">The disability degree.</param>
    public TBuilder WithDisability(DisabilityDegreeId degree)
    {
        _disability = degree;
        return This;
    }

    /// <summary>Marks the employee as a pensioner, who pays the support premium (SGDP) instead of SGK and unemployment insurance. Default: no.</summary>
    /// <param name="isPensioner">Whether the employee is a pensioner.</param>
    public TBuilder AsPensioner(bool isPensioner = true)
    {
        _isPensioner = isPensioner;
        return This;
    }

    /// <summary>Sets whether the taxes on the minimum wage are exempt: for everybody from 2022 on, before that for the incentives 17103 and 27103. Default: yes.</summary>
    /// <param name="apply">Whether the exemption applies.</param>
    public TBuilder WithMinWageExemption(bool apply = true)
    {
        _applyMinWageExemption = apply;
        return This;
    }

    /// <summary>
    /// Applies the employer discount on the SGK premium (Law 5510, article 81): 5, 4 or 2 points, as the sector and the month say.
    /// It has no effect for pensioners and for some employee types. Default: no discount.
    /// </summary>
    /// <param name="sector">The sector of the workplace, or null for no discount.</param>
    public TBuilder WithEmployerDiscount(EmployerSector? sector)
    {
        _employerDiscount = sector;
        return This;
    }

    /// <summary>Sets the family situation for the minimum living allowance (AGI), which existed until the end of 2021.</summary>
    /// <param name="configure">Sets the spouse status and the number of children.</param>
    public TBuilder WithAgi(Action<IAgiBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        var agiBuilder = new AgiBuilder();
        configure(agiBuilder);
        _agi = agiBuilder.Build();
        return This;
    }

    /// <summary>Sets the education of an R&amp;D employee, which decides the income tax exemption of law 5746.</summary>
    /// <param name="configure">Sets the education type.</param>
    public TBuilder WithRnDSettings(Action<IRnDBuilder> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        var rndBuilder = new RnDBuilder();
        configure(rndBuilder);
        _rnd = rndBuilder.Build();
        return This;
    }

    /// <summary>Makes the request without calculating it, for example to store or to inspect it.</summary>
    /// <param name="months">The twelve months of the year in order.</param>
    public SalaryCalculationRequest Build(IEnumerable<MonthlyInput> months) => new(
        _mode,
        _year,
        months as IReadOnlyList<MonthlyInput> ?? [.. months],
        _employeeType,
        _disability,
        _isPensioner,
        _applyMinWageExemption,
        _employerDiscount,
        _agi,
        _rnd,
        IsAgiIncludedInNet);

    /// <summary>Calculates a year with the same salary and 30 worked days in every month.</summary>
    /// <param name="monthlySalary">The monthly amount in TRY: gross, desired net or total employer cost, as the entry point says.</param>
    /// <returns>The calculated year, or the errors of the input.</returns>
    public Result<YearlySalarySnapshot> Calculate(decimal monthlySalary) => Calculate(MonthlyInput.Uniform(monthlySalary));

    /// <summary>Calculates a year from its months, for example with a raise or with a partial month.</summary>
    /// <param name="months">The twelve months of the year in order.</param>
    /// <returns>The calculated year, or the errors of the input.</returns>
    public Result<YearlySalarySnapshot> Calculate(IEnumerable<MonthlyInput> months) => _calculator.Calculate(Build(months));

    /// <summary>Calculates a year from the months that <c>MonthlyInput.FillForward</c> or <c>MonthlyInput.FillBackward</c> made.</summary>
    /// <param name="monthsResult">The months, or the errors that kept them from being made.</param>
    /// <returns>The calculated year, or the errors of the months or the input.</returns>
    public Result<YearlySalarySnapshot> Calculate(Result<IReadOnlyList<MonthlyInput>> monthsResult)
    {
        ArgumentNullException.ThrowIfNull(monthsResult);

        return monthsResult.IsFailure ? Result<YearlySalarySnapshot>.Failure(monthsResult.Errors) : Calculate(monthsResult.Value);
    }
}
