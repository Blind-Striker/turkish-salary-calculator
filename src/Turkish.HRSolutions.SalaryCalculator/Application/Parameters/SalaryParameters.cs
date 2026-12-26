using System.Collections.Immutable;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Domain.Services;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// The wages, brackets and rates that a calculator uses: those that ship with the library, your own, or both.
/// </summary>
/// <remarks>
/// <para>
/// The object is immutable, safe to share between threads, and checked when it is made. Data that cannot be right throws
/// <see cref="SalaryCalculatorConfigurationException"/>, whose <see cref="SalaryCalculatorConfigurationException.Errors"/> name
/// every fault. A file is read once; a changed file needs a new object.
/// </para>
/// <para>
/// Rates are fractions of 1, so 14 % is <c>0.14</c>. Amounts are in TRY.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// // The parameters of the library, and a year of your own on top
/// var parameters = SalaryParameters.Embedded.WithYearsFromFile("2027.json");
/// </code>
/// </example>
public sealed class SalaryParameters
{
    private readonly bool _isEmbedded;
    private readonly ImmutableArray<YearParameter> _years;

    /// <summary>A calculation walks through these arrays. The immutable lists of the constants are trees and slower to walk.</summary>
    private readonly EmployeeTypeConstant[] _employeeTypes;
    private readonly EmployeeEducationTypeConstant[] _educationTypes;
    private readonly DisabilityConstant[] _disabilityOptions;
    private readonly AgiConstant[] _agiOptions;

    private SalaryParameters(ImmutableArray<YearParameter> years, PayrollConstants constants, bool isEmbedded = false)
    {
        _isEmbedded = isEmbedded;
        _years = years;
        Constants = constants;
        _employeeTypes = [.. constants.EmployeeTypes];
        _educationTypes = [.. constants.EducationTypes];
        _disabilityOptions = [.. constants.DisabilityOptions];
        _agiOptions = [.. constants.AgiOptions];
    }

    /// <summary>The same constants with other years. They share everything that belongs to the constants.</summary>
    private SalaryParameters(ImmutableArray<YearParameter> years, SalaryParameters constants)
    {
        _years = years;
        Constants = constants.Constants;
        _employeeTypes = constants._employeeTypes;
        _educationTypes = constants._educationTypes;
        _disabilityOptions = constants._disabilityOptions;
        _agiOptions = constants._agiOptions;
    }

    /// <summary>
    /// The parameters that ship with the library. They are read once in a process, on first use, and every calculator without
    /// parameters of its own shares them.
    /// </summary>
    public static SalaryParameters Embedded { get; } = ReadEmbedded();

    /// <summary>
    /// The calendar years that can be calculated, in ascending order.
    /// </summary>
    public IReadOnlyList<int> AvailableYears => field ??= [.. _years.Select(static year => year.Year)];

    /// <summary>
    /// The wages, brackets and disability deductions of each year, in ascending order.
    /// </summary>
    public IReadOnlyList<YearParameter> Years => field ??= _years;

    /// <summary>
    /// The premium and stamp tax rates by period, and the employee, education, disability and AGI types.
    /// </summary>
    public PayrollConstants Constants { get; }

    /// <summary>
    /// Names the data, so that a result can be traced to it: <c>embedded</c> and the version of the library, or <c>custom</c> and
    /// a hash. Equal data has an equal revision, whether it came from a file, a text or a database.
    /// </summary>
    /// <remarks>
    /// The hash is worked out on the first read. It takes a number as it is written, so <c>33030.0</c> and <c>33030</c> differ.
    /// </remarks>
    public string Revision => field ??= _isEmbedded ? ParameterRevision.OfEmbedded() : ParameterRevision.OfCustom(_years, Constants);

    /// <summary>
    /// Reads two files with the structure of <c>year-constants.json</c> and <c>calculation-constants.json</c>. They replace
    /// everything that ships with the library.
    /// </summary>
    /// <param name="yearsPath">The path of the file with the wages, brackets and disability deductions of each year.</param>
    /// <param name="constantsPath">The path of the file with the rates and types.</param>
    /// <exception cref="SalaryCalculatorConfigurationException">A file cannot be read or used.</exception>
    public static SalaryParameters FromFiles(string yearsPath, string constantsPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(yearsPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(constantsPath);

        var faults = new ParameterFaults();
        var reader = new ParameterReader(faults);
        var years = reader.Read(new FileParameterSource(yearsPath), SalaryCalculatorJsonContext.Default.YearsFile);
        var constants = reader.Read(new FileParameterSource(constantsPath), SalaryCalculatorJsonContext.Default.ConstantsFile);

        return Create(years?.Years ?? default, constants?.ToConstants(), faults);
    }

    /// <summary>
    /// Reads the content of the same two files from texts, for example from blob storage, an HTTP answer or a column of a table.
    /// </summary>
    /// <param name="years">The JSON with the wages, brackets and disability deductions of each year.</param>
    /// <param name="constants">The JSON with the rates and types.</param>
    /// <exception cref="SalaryCalculatorConfigurationException">A text cannot be read or used.</exception>
    public static SalaryParameters FromJson(string years, string constants)
    {
        ArgumentNullException.ThrowIfNull(years);
        ArgumentNullException.ThrowIfNull(constants);

        var faults = new ParameterFaults();
        var reader = new ParameterReader(faults);
        var yearsFile = reader.ReadText(nameof(years), years, SalaryCalculatorJsonContext.Default.YearsFile);
        var constantsFile = reader.ReadText(nameof(constants), constants, SalaryCalculatorJsonContext.Default.ConstantsFile);

        return Create(yearsFile?.Years ?? default, constantsFile?.ToConstants(), faults);
    }

    /// <summary>
    /// Takes data that you made yourself, for example from the tables of a database.
    /// </summary>
    /// <param name="years">The years, in any order. The list is copied.</param>
    /// <param name="constants">The rates and types.</param>
    /// <exception cref="SalaryCalculatorConfigurationException">The data cannot be used.</exception>
    public static SalaryParameters FromData(IEnumerable<YearParameter> years, PayrollConstants constants)
    {
        ArgumentNullException.ThrowIfNull(years);
        ArgumentNullException.ThrowIfNull(constants);

        return Create([.. years], constants, new ParameterFaults());
    }

    /// <summary>
    /// Adds years, or corrects them: a year that is there already is replaced, and every other year stays as it is.
    /// </summary>
    /// <param name="years">At least one year. The list is copied.</param>
    /// <returns>New parameters; these ones do not change.</returns>
    /// <exception cref="SalaryCalculatorConfigurationException">The years cannot be used.</exception>
    public SalaryParameters WithYears(IEnumerable<YearParameter> years)
    {
        ArgumentNullException.ThrowIfNull(years);

        return Overlay([.. years], new ParameterFaults());
    }

    /// <summary>
    /// Adds or corrects the years of a file with the structure of <c>year-constants.json</c>. The file holds only these years.
    /// </summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>New parameters; these ones do not change.</returns>
    /// <exception cref="SalaryCalculatorConfigurationException">The file cannot be read or used.</exception>
    public SalaryParameters WithYearsFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var faults = new ParameterFaults();
        var years = new ParameterReader(faults).Read(new FileParameterSource(path), SalaryCalculatorJsonContext.Default.YearsFile);

        return Overlay(years?.Years ?? default, faults);
    }

    /// <summary>
    /// Replaces the rates and types, and keeps the years.
    /// </summary>
    /// <param name="constants">The new rates and types, for example a copy of <see cref="Constants"/> with one more period.</param>
    /// <returns>New parameters; these ones do not change.</returns>
    /// <exception cref="SalaryCalculatorConfigurationException">The rates or types cannot be used.</exception>
    public SalaryParameters WithConstants(PayrollConstants constants)
    {
        ArgumentNullException.ThrowIfNull(constants);

        return Create(_years, constants, new ParameterFaults());
    }

    /// <summary>
    /// Replaces the rates and types by those of a file with the structure of <c>calculation-constants.json</c>, and keeps the years.
    /// </summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>New parameters; these ones do not change.</returns>
    /// <exception cref="SalaryCalculatorConfigurationException">The file cannot be read or used.</exception>
    public SalaryParameters WithConstantsFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var faults = new ParameterFaults();
        var constants = new ParameterReader(faults).Read(new FileParameterSource(path), SalaryCalculatorJsonContext.Default.ConstantsFile);

        return Create(_years, constants?.ToConstants(), faults);
    }

    internal YearParameter? FindYear(int year) => FindYear(_years, year);

    internal decimal FindAgiRate(SpouseStatus spouse, int numberOfChildren) => AgiRatePolicy.Find(_agiOptions, spouse, numberOfChildren);

    internal EmployeeTypeConstant? FindEmployeeType(EmployeeTypeId id) => ParameterLookup.Find(_employeeTypes, static type => type.Id, id.Value);

    internal DisabilityConstant? FindDisability(DisabilityDegreeId id) => ParameterLookup.Find(_disabilityOptions, static option => option.Degree, id.Value);

    internal EmployeeEducationTypeConstant? FindEducationType(EducationTypeId id) => ParameterLookup.Find(_educationTypes, static type => type.Id, id.Value);

    private static SalaryParameters ReadEmbedded()
    {
        var faults = new ParameterFaults();
        var reader = new ParameterReader(faults);
        var years = reader.Read(new EmbeddedParameterSource("year-constants.json"), SalaryCalculatorJsonContext.Default.YearsFile);
        var constants = reader.Read(new EmbeddedParameterSource("calculation-constants.json"), SalaryCalculatorJsonContext.Default.ConstantsFile);

        return Create(years?.Years ?? default, constants?.ToConstants(), faults, isEmbedded: true);
    }

    private static SalaryParameters Create(ImmutableArray<YearParameter> years, PayrollConstants? constants, ParameterFaults faults, bool isEmbedded = false)
    {
        ParameterValidator.Check(years, constants, faults);
        faults.ThrowIfAny();

        // Constants that could not be read are a fault, so here they exist.
        return new SalaryParameters(Merge([], years), constants!, isEmbedded);
    }

    private SalaryParameters Overlay(ImmutableArray<YearParameter> years, ParameterFaults faults)
    {
        ParameterValidator.CheckYears(years, Constants, faults);
        faults.ThrowIfAny();

        return new SalaryParameters(Merge(_years, years), this);
    }

    /// <summary>The replacements and every other current year, in ascending order.</summary>
    private static ImmutableArray<YearParameter> Merge(ImmutableArray<YearParameter> current, ImmutableArray<YearParameter> replacements)
    {
        var merged = ImmutableArray.CreateBuilder<YearParameter>(current.Length + replacements.Length);
        merged.AddRange(replacements);

        for (var i = 0; i < current.Length; i++)
        {
            if (FindYear(replacements, current[i].Year) is null)
            {
                merged.Add(current[i]);
            }
        }

        merged.Sort(static (left, right) => left.Year.CompareTo(right.Year));

        return merged.DrainToImmutable();
    }

    /// <summary>Starts at the end, because most payrolls are of the latest year.</summary>
    private static YearParameter? FindYear(ImmutableArray<YearParameter> years, int year)
    {
        for (var i = years.Length - 1; i >= 0; i--)
        {
            if (years[i].Year == year)
            {
                return years[i];
            }
        }

        return null;
    }
}
