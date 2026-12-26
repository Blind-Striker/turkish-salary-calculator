using Turkish.HRSolutions.SalaryCalculator.Application.Builders;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Fluent builder for <see cref="SalaryCalculationRequest"/>.
/// </summary>
public sealed class SalaryCalculationRequestBuilder
{
    private CalculationSettings _settings;
    private IReadOnlyList<MonthlyInput>? _months;
    private IReadOnlyList<Error> _monthErrors = [];

    internal SalaryCalculationRequestBuilder(int year) => _settings = new CalculationSettings(CalculationMode.GrossToNet, year);

    /// <summary>
    /// Sets the calculation mode.
    /// </summary>
    public SalaryCalculationRequestBuilder WithMode(CalculationMode mode)
    {
        _settings = _settings with { Mode = mode };
        return this;
    }

    /// <summary>
    /// Sets the monthly input data.
    /// </summary>
    public SalaryCalculationRequestBuilder WithMonths(IReadOnlyList<MonthlyInput> months)
    {
        _months = months;
        _monthErrors = [];
        return this;
    }

    /// <summary>
    /// Sets the months from a plan. The calculation, not <see cref="Build"/>, reports the errors of the plan.
    /// </summary>
    public SalaryCalculationRequestBuilder WithMonths(MonthPlan plan)
    {
        ArgumentNullException.ThrowIfNull(plan);

        var months = plan.ToMonths();
        _months = months.GetValueOrDefault([]);
        _monthErrors = months.Errors;
        return this;
    }

    /// <summary>
    /// Sets the employee type.
    /// </summary>
    public SalaryCalculationRequestBuilder WithEmployeeType(EmployeeTypeId employeeType)
    {
        _settings = _settings with { EmployeeType = employeeType };
        return this;
    }

    /// <summary>
    /// Sets the disability degree.
    /// </summary>
    public SalaryCalculationRequestBuilder WithDisability(DisabilityDegreeId disability)
    {
        _settings = _settings with { Disability = disability };
        return this;
    }

    /// <summary>
    /// Sets the pensioner flag.
    /// </summary>
    public SalaryCalculationRequestBuilder AsPensioner(bool isPensioner = true)
    {
        _settings = _settings with { IsPensioner = isPensioner };
        return this;
    }

    /// <summary>
    /// Sets whether to apply minimum wage tax exemption (2022+).
    /// </summary>
    public SalaryCalculationRequestBuilder WithMinWageExemption(bool apply = true)
    {
        _settings = _settings with { ApplyMinWageExemption = apply };
        return this;
    }

    /// <summary>
    /// Applies the employer discount on the SGK premium (Law 5510, article 81) for the sector of the workplace; null leaves it out.
    /// </summary>
    public SalaryCalculationRequestBuilder WithEmployerDiscount(EmployerSector? sector)
    {
        _settings = _settings with { EmployerDiscount = sector };
        return this;
    }

    /// <summary>
    /// Sets AGI settings for years before 2022.
    /// </summary>
    public SalaryCalculationRequestBuilder WithAgi(AgiSettings agi)
    {
        _settings = _settings with { Agi = agi };
        return this;
    }

    /// <summary>
    /// Sets R&amp;D settings for 5746 employee types.
    /// </summary>
    public SalaryCalculationRequestBuilder WithRnD(RnDSettings rnd)
    {
        _settings = _settings with { Education = rnd?.Education };
        return this;
    }

    /// <summary>
    /// Sets whether the desired net salary includes AGI amount.
    /// Only applicable for <see cref="CalculationMode.NetToGross"/> calculations.
    /// </summary>
    public SalaryCalculationRequestBuilder WithAgiIncludedInNet(bool include = true)
    {
        _settings = _settings with { IsAgiIncludedInNet = include };
        return this;
    }

    /// <summary>
    /// Builds the request. Throws if required fields are missing.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if months are not specified.</exception>
    public SalaryCalculationRequest Build()
    {
        if (_months is null || (_months.Count == 0 && _monthErrors.Count == 0))
        {
            throw new InvalidOperationException("Monthly input data is required. Use WithMonths() to specify.");
        }

        return _settings.ToRequest(_months, _monthErrors);
    }
}
