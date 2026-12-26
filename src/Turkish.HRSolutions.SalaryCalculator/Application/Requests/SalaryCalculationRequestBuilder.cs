using System.Diagnostics.Contracts;
using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Application.Builders;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Fluent builder for <see cref="SalaryCalculationRequest"/>. Every step returns a new value and leaves this one as it is.
/// </summary>
[StructLayout(LayoutKind.Auto)]
public readonly record struct SalaryCalculationRequestBuilder
{
    internal SalaryCalculationRequestBuilder(int year, CalculationMode mode) => Settings = new CalculationSettings(mode, year);

    private CalculationSettings Settings { get; init; }

    private IReadOnlyList<MonthlyInput>? Months { get; init; }

    private IReadOnlyList<Error> MonthErrors { get; init; } = [];

    /// <summary>
    /// Sets the monthly input data. The builder keeps its own copy.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithMonths(IReadOnlyList<MonthlyInput> months) => this with { Months = SalaryCalculationRequest.Freeze(months), MonthErrors = [] };

    /// <summary>
    /// Sets the months from a plan. The calculation, not <see cref="Build"/>, reports the errors of the plan.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithMonths(MonthPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        var months = plan.ToMonths();
        return this with { Months = months.GetValueOrDefault([]), MonthErrors = months.Errors };
    }

    /// <summary>
    /// Sets the employee type.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithEmployeeType(EmployeeTypeId employeeType) => this with { Settings = Settings with { EmployeeType = employeeType } };

    /// <summary>
    /// Sets the disability degree.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithDisability(DisabilityDegreeId disability) => this with { Settings = Settings with { Disability = disability } };

    /// <summary>
    /// Sets the pensioner flag.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder AsPensioner(bool isPensioner = true) => this with { Settings = Settings with { IsPensioner = isPensioner } };

    /// <summary>
    /// Sets whether to apply minimum wage tax exemption (2022+).
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithMinWageExemption(bool apply = true) => this with { Settings = Settings with { IsMinWageExemptionOff = !apply } };

    /// <summary>
    /// Applies the employer discount on the SGK premium (Law 5510, article 81) for the sector of the workplace; null leaves it out.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithEmployerDiscount(EmployerSector? sector) => this with { Settings = Settings with { EmployerDiscount = sector } };

    /// <summary>
    /// Sets AGI settings for years before 2022; null leaves the allowance out.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithAgi(AgiSettings? agi) => this with { Settings = Settings with { Agi = agi } };

    /// <summary>
    /// Sets R&amp;D settings for 5746 employee types; null means other personnel.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithRnD(RnDSettings? rnd) => this with { Settings = Settings with { Education = rnd?.Education } };

    /// <summary>
    /// Sets whether the desired net salary includes AGI amount.
    /// Only applicable for <see cref="CalculationMode.NetToGross"/> calculations.
    /// </summary>
    [Pure]
    public SalaryCalculationRequestBuilder WithAgiIncludedInNet(bool include = true) => this with { Settings = Settings with { IsAgiIncludedInNet = include } };

    /// <summary>
    /// Builds the request. Throws if required fields are missing.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if months are not specified.</exception>
    public SalaryCalculationRequest Build()
    {
        if (Months is null || (Months.Count == 0 && MonthErrors.Count == 0))
        {
            throw new InvalidOperationException("Monthly input data is required. Use WithMonths() to specify.");
        }

        return Settings.ToRequest(Months, MonthErrors);
    }
}
