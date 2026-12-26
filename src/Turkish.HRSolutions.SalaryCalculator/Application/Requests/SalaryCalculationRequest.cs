using System.Collections.Immutable;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Unified salary calculation request that supports all calculation modes.
/// </summary>
/// <remarks>
/// <para>
/// This is the primary request type for salary calculations. The <see cref="Mode"/> property
/// determines how the salary amount is interpreted (gross, net, or total employer cost).
/// </para>
/// <para>
/// <b>Usage via fluent builder:</b>
/// <code>
/// // Gross to Net
/// var request = SalaryCalculationRequest.For(2024, CalculationMode.GrossToNet)
///     .WithMonths(MonthlyInput.Uniform(50000m))
///     .Build();
///
/// // Net to Gross with AGI included
/// var request = SalaryCalculationRequest.For(2021, CalculationMode.NetToGross)
///     .WithMonths(MonthlyInput.Uniform(5000m))
///     .WithAgi(AgiSettings.MarriedSpouseNotWorking(numberOfChildren: 2))
///     .WithAgiIncludedInNet()
///     .Build();
/// </code>
/// </para>
/// <para>
/// <b>Alternative:</b> Use the fluent calls of a calculator (<c>UseGrossToNet</c>, <c>UseNetToGross</c>,
/// <c>UseTotalToGross</c>) for a more guided API.
/// </para>
/// </remarks>
/// <param name="Mode">The calculation mode determining how the salary amount is interpreted.</param>
/// <param name="Year">The calculation year (required).</param>
/// <param name="Months">Monthly input data - 12 months of salary amounts (required).</param>
/// <param name="EmployeeType">Employee type for tax/exemption calculation.</param>
/// <param name="Disability">Disability degree for tax deduction.</param>
/// <param name="IsPensioner">If true, the employee is retired and re-employed (different SSK rates).</param>
/// <param name="ApplyMinWageExemption">Apply minimum wage income tax exemption (2022+).</param>
/// <param name="EmployerDiscount">
/// The sector of the workplace when the employer uses the discount on the SGK premium (Law 5510, article 81), or null without it.
/// The points follow from the sector and the month.
/// </param>
/// <param name="Agi">AGI settings for years before 2022.</param>
/// <param name="RnD">R&amp;D settings for 5746 employee types.</param>
/// <param name="IsAgiIncludedInNet">
/// If true, the desired net salary includes AGI amount (binary search target adjustment).
/// Only applies to <see cref="CalculationMode.NetToGross"/> calculations. Default: false.
/// </param>
public sealed record SalaryCalculationRequest(
    CalculationMode Mode,
    int Year,
    IReadOnlyList<MonthlyInput> Months,
    EmployeeTypeId EmployeeType = default,
    DisabilityDegreeId Disability = default,
    bool IsPensioner = false,
    bool ApplyMinWageExemption = true,
    EmployerSector? EmployerDiscount = null,
    AgiSettings? Agi = null,
    RnDSettings? RnD = null,
    bool IsAgiIncludedInNet = false)
{
    /// <summary>
    /// Gets the monthly inputs. The request keeps its own copy, so a later change to a list or an array does not reach it.
    /// </summary>
    public IReadOnlyList<MonthlyInput> Months
    {
        get;
        init
        {
            field = Freeze(value);

            // New months in a copy take the place of the ones that could not be made.
            MonthErrors = [];
        }
    } = Freeze(Months);

    /// <summary>The errors that kept the months from being made. The calculation reports them together with those of the other input.</summary>
    internal IReadOnlyList<Error> MonthErrors { get; init; } = [];

    /// <summary>
    /// Gets the employee type, defaulting to Standard if not specified.
    /// </summary>
    public EmployeeTypeId EmployeeType { get; init; } = EmployeeType == default
        ? EmployeeTypeId.Standard
        : EmployeeType;

    /// <summary>
    /// Gets the disability degree, defaulting to None if not specified.
    /// </summary>
    public DisabilityDegreeId Disability { get; init; } = Disability == default
        ? DisabilityDegreeId.None
        : Disability;

    /// <summary>
    /// Starts building a salary calculation request for the specified year and direction.
    /// </summary>
    /// <param name="year">The calculation year.</param>
    /// <param name="mode">What the entered salary means.</param>
    /// <returns>A builder to configure the request.</returns>
    public static SalaryCalculationRequestBuilder For(int year, CalculationMode mode) => new(year, mode);

    /// <summary>
    /// Copies the months unless nobody can change them. A null list stays null, so that the calculation can answer with an error.
    /// </summary>
    internal static IReadOnlyList<MonthlyInput> Freeze(IReadOnlyList<MonthlyInput> months) => months switch
    {
        null => null!,
        ImmutableArray<MonthlyInput> { IsDefault: true } => (ImmutableArray<MonthlyInput>)[],
        ImmutableArray<MonthlyInput> => months,
        _ => (ImmutableArray<MonthlyInput>)[.. months],
    };
}
