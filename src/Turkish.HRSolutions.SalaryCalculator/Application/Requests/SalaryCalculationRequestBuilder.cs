using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Requests;

/// <summary>
/// Fluent builder for <see cref="SalaryCalculationRequest"/>.
/// </summary>
public sealed class SalaryCalculationRequestBuilder
{
    private readonly int _year;
    private CalculationMode _mode = CalculationMode.GrossToNet;
    private IReadOnlyList<MonthlyInput>? _months;
    private EmployeeTypeId _employeeType;
    private DisabilityDegreeId _disability;
    private bool _isPensioner;
    private bool _applyMinWageExemption = true;
    private EmployerSector? _employerDiscount;
    private AgiSettings? _agi;
    private RnDSettings? _rnd;
    private bool _isAgiIncludedInNet;

    internal SalaryCalculationRequestBuilder(int year) => _year = year;

    /// <summary>
    /// Sets the calculation mode.
    /// </summary>
    public SalaryCalculationRequestBuilder WithMode(CalculationMode mode)
    {
        _mode = mode;
        return this;
    }

    /// <summary>
    /// Sets the monthly input data.
    /// </summary>
    public SalaryCalculationRequestBuilder WithMonths(IReadOnlyList<MonthlyInput> months)
    {
        _months = months;
        return this;
    }

    /// <summary>
    /// Sets the employee type.
    /// </summary>
    public SalaryCalculationRequestBuilder WithEmployeeType(EmployeeTypeId employeeType)
    {
        _employeeType = employeeType;
        return this;
    }

    /// <summary>
    /// Sets the disability degree.
    /// </summary>
    public SalaryCalculationRequestBuilder WithDisability(DisabilityDegreeId disability)
    {
        _disability = disability;
        return this;
    }

    /// <summary>
    /// Sets the pensioner flag.
    /// </summary>
    public SalaryCalculationRequestBuilder AsPensioner(bool isPensioner = true)
    {
        _isPensioner = isPensioner;
        return this;
    }

    /// <summary>
    /// Sets whether to apply minimum wage tax exemption (2022+).
    /// </summary>
    public SalaryCalculationRequestBuilder WithMinWageExemption(bool apply = true)
    {
        _applyMinWageExemption = apply;
        return this;
    }

    /// <summary>
    /// Applies the employer discount on the SGK premium (Law 5510, article 81) for the sector of the workplace; null leaves it out.
    /// </summary>
    public SalaryCalculationRequestBuilder WithEmployerDiscount(EmployerSector? sector)
    {
        _employerDiscount = sector;
        return this;
    }

    /// <summary>
    /// Sets AGI settings for years before 2022.
    /// </summary>
    public SalaryCalculationRequestBuilder WithAgi(AgiSettings agi)
    {
        _agi = agi;
        return this;
    }

    /// <summary>
    /// Sets R&amp;D settings for 5746 employee types.
    /// </summary>
    public SalaryCalculationRequestBuilder WithRnD(RnDSettings rnd)
    {
        _rnd = rnd;
        return this;
    }

    /// <summary>
    /// Sets whether the desired net salary includes AGI amount.
    /// Only applicable for <see cref="CalculationMode.NetToGross"/> calculations.
    /// </summary>
    public SalaryCalculationRequestBuilder WithAgiIncludedInNet(bool include = true)
    {
        _isAgiIncludedInNet = include;
        return this;
    }

    /// <summary>
    /// Builds the request. Throws if required fields are missing.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown if months are not specified.</exception>
    public SalaryCalculationRequest Build()
    {
        if (_months is null || _months.Count == 0)
        {
            throw new InvalidOperationException("Monthly input data is required. Use WithMonths() to specify.");
        }

        return new SalaryCalculationRequest(
            _mode,
            _year,
            _months,
            _employeeType,
            _disability,
            _isPensioner,
            _applyMinWageExemption,
            _employerDiscount,
            _agi,
            _rnd,
            _isAgiIncludedInNet);
    }
}
