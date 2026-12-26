using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Application.Builders;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// The settings of a calculation for one year. Every step returns a new value and leaves this one as it is, so a calculation can
/// be kept, shared between threads and used for many salaries.
/// </summary>
/// <typeparam name="TDirection"><see cref="GrossToNet"/>, <see cref="NetToGross"/> or <see cref="TotalToGross"/>: what the entered salary means.</typeparam>
[StructLayout(LayoutKind.Auto)]
public readonly record struct Calculation<TDirection>
{
    private readonly ISalaryCalculator? _calculator;

    internal Calculation(ISalaryCalculator calculator, CalculationSettings settings)
    {
        _calculator = calculator;
        Settings = settings;
    }

    internal CalculationSettings Settings { get; init; }

    private ISalaryCalculator Calculator => _calculator ?? throw new InvalidOperationException(
        "This calculation is a default value without a calculator. Start with UseGrossToNet, UseNetToGross or UseTotalToGross of a calculator.");

    /// <summary>Sets the employee type, which decides the premiums, taxes and incentives that apply. Default: standard employee.</summary>
    /// <param name="type">The employee type.</param>
    [Pure]
    public Calculation<TDirection> WithEmployeeType(EmployeeTypeId type) => this with { Settings = Settings with { EmployeeType = type } };

    /// <summary>Sets the disability degree, which lowers the income tax base by a fixed monthly amount. Default: none.</summary>
    /// <param name="degree">The disability degree.</param>
    [Pure]
    public Calculation<TDirection> WithDisability(DisabilityDegreeId degree) => this with { Settings = Settings with { Disability = degree } };

    /// <summary>Marks the employee as a pensioner, who pays the support premium (SGDP) instead of SGK and unemployment insurance. Default: no.</summary>
    /// <param name="isPensioner">Whether the employee is a pensioner.</param>
    [Pure]
    public Calculation<TDirection> AsPensioner(bool isPensioner = true) => this with { Settings = Settings with { IsPensioner = isPensioner } };

    /// <summary>Sets whether the taxes on the minimum wage are exempt: for everybody from 2022 on, before that for the incentives 17103 and 27103. Default: yes.</summary>
    /// <param name="apply">Whether the exemption applies.</param>
    [Pure]
    public Calculation<TDirection> WithMinWageExemption(bool apply = true) => this with { Settings = Settings with { IsMinWageExemptionOff = !apply } };

    /// <summary>
    /// Applies the employer discount on the SGK premium (Law 5510, article 81): 5, 4 or 2 points, as the sector and the month say.
    /// It has no effect for pensioners and for some employee types. Default: no discount.
    /// </summary>
    /// <param name="sector">The sector of the workplace, or null for no discount.</param>
    [Pure]
    public Calculation<TDirection> WithEmployerDiscount(EmployerSector? sector) => this with { Settings = Settings with { EmployerDiscount = sector } };

    /// <summary>Sets the family situation for the minimum living allowance (AGI), which existed until the end of 2021. Default: no allowance.</summary>
    /// <param name="agi">The spouse status and the number of children, which replace an earlier setting as a whole, or null for no allowance.</param>
    [Pure]
    public Calculation<TDirection> WithAgi(AgiSettings? agi) => this with { Settings = Settings with { Agi = agi } };

    /// <summary>Sets the education of an R&amp;D employee, which decides the income tax exemption of law 5746. Default: other personnel.</summary>
    /// <param name="education">The education.</param>
    [Pure]
    public Calculation<TDirection> WithEducation(EducationTypeId education) => this with { Settings = Settings with { Education = education } };

    /// <summary>Makes the request without calculating it, for example to store or to inspect it.</summary>
    /// <param name="months">The twelve months of the year in order.</param>
    public SalaryCalculationRequest Build(IEnumerable<MonthlyInput> months) => Settings.ToRequest(months as IReadOnlyList<MonthlyInput> ?? [.. months], []);

    /// <summary>Calculates a year with the same salary and 30 worked days in every month.</summary>
    /// <param name="monthlySalary">The monthly amount in TRY: gross, desired net or total employer cost, as the entry point says.</param>
    /// <returns>The calculated year, or the errors of the input.</returns>
    public Result<YearlySalarySnapshot> Calculate(decimal monthlySalary) => Calculate(MonthlyInput.Uniform(monthlySalary));

    /// <summary>Calculates a year from its months, for example with a raise or with a partial month.</summary>
    /// <param name="months">The twelve months of the year in order.</param>
    /// <returns>The calculated year, or the errors of the input.</returns>
    public Result<YearlySalarySnapshot> Calculate(IEnumerable<MonthlyInput> months) => Calculator.Calculate(Build(months));

    /// <summary>Calculates a year from the months that <c>MonthlyInput.FillForward</c> or <c>MonthlyInput.FillBackward</c> made.</summary>
    /// <param name="months">The months, or the errors that kept them from being made.</param>
    /// <returns>The calculated year, or the errors of the months together with those of the other input.</returns>
    public Result<YearlySalarySnapshot> Calculate(Result<IReadOnlyList<MonthlyInput>> months)
    {
        ArgumentNullException.ThrowIfNull(months);

        return months.IsSuccess ? Calculate(months.Value) : Calculator.Calculate(Settings.ToRequest([], months.Errors));
    }

    /// <summary>Calculates a year whose months differ.</summary>
    /// <param name="plan">The months.</param>
    /// <returns>The calculated year, or the errors of the plan together with those of the other input.</returns>
    public Result<YearlySalarySnapshot> Calculate(MonthPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        return Calculate(plan.ToMonths());
    }
}
