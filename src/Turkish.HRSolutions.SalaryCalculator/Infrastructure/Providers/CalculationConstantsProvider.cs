using System.Collections.Frozen;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

/// <summary>
/// The premium and tax rates and the employee, education, disability and AGI types, read once from <c>calculation-constants.json</c>.
/// </summary>
public sealed class CalculationConstantsProvider : ICalculationConstantsProvider
{
    private readonly Lazy<Result<PayrollConstants>> _file;
    private readonly Lazy<FrozenDictionary<int, EmployeeTypeConstant>> _employeeTypes;
    private readonly Lazy<FrozenDictionary<int, DisabilityConstant>> _disabilities;
    private readonly Lazy<FrozenDictionary<int, EmployeeEducationTypeConstant>> _educationTypes;
    private readonly Lazy<FrozenDictionary<int, AgiConstant>> _agiOptions;

    private CalculationConstantsProvider(IParameterSource source)
    {
        _file = new Lazy<Result<PayrollConstants>>(() =>
        {
            var file = new JsonLoader(source).Load(SalaryCalculatorJsonContext.Default.ConstantsFile);

            return file.IsSuccess ? Result<PayrollConstants>.Success(file.Value.ToConstants()) : Result<PayrollConstants>.Failure(file.Errors);
        });
        _employeeTypes = Index(() => AllEmployeeTypes, static type => type.Id);
        _disabilities = Index(() => File?.DisabilityOptions ?? [], static disability => disability.Degree);
        _educationTypes = Index(() => AllEducationTypes, static type => type.Id);
        _agiOptions = Index(() => AllAgiOptions, static option => option.Id);
    }

    /// <summary>
    /// The constants that ship with the library. Every calculator without a file of its own shares them.
    /// </summary>
    public static CalculationConstantsProvider Embedded { get; } = new(new EmbeddedParameterSource("calculation-constants.json"));

    /// <inheritdoc />
    public IReadOnlyList<Error> LoadErrors => _file.Value.Errors;

    /// <inheritdoc />
    /// <exception cref="SalaryCalculatorConfigurationException">The file could not be read; the message says why.</exception>
    public CalculationConstant Constants => File?.CalculationConstants ?? throw new SalaryCalculatorConfigurationException(
        "Failed to load calculation constants: " + string.Join("; ", LoadErrors.Select(error => error.Message)));

    /// <inheritdoc />
    public IReadOnlyList<EmployeeTypeConstant> AllEmployeeTypes => File?.EmployeeTypes ?? [];

    /// <inheritdoc />
    public IReadOnlyList<EmployeeEducationTypeConstant> AllEducationTypes => File?.EducationTypes ?? [];

    /// <inheritdoc />
    public IReadOnlyList<AgiConstant> AllAgiOptions => File?.AgiOptions ?? [];

    /// <summary>The content of the file, or null when it could not be read.</summary>
    internal PayrollConstants? File => _file.Value.GetValueOrDefault();

    /// <summary>
    /// Uses a constants file of your own. The file is read at the first question, and only once.
    /// </summary>
    /// <param name="path">The path of a file with the structure of <c>calculation-constants.json</c>.</param>
    /// <returns>The provider. <see cref="LoadErrors"/> says whether the file could be read.</returns>
    public static CalculationConstantsProvider FromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return new CalculationConstantsProvider(new FileParameterSource(path));
    }

    /// <inheritdoc />
    public EmployeeTypeConstant? GetEmployeeType(EmployeeTypeId typeId) => GetEmployeeType(typeId.Value);

    /// <inheritdoc />
    public EmployeeTypeConstant? GetEmployeeType(int typeId) => _employeeTypes.Value.GetValueOrDefault(typeId);

    /// <inheritdoc />
    public DisabilityConstant? GetDisability(DisabilityDegreeId degreeId) => GetDisability(degreeId.Value);

    /// <inheritdoc />
    public DisabilityConstant? GetDisability(int degree) => _disabilities.Value.GetValueOrDefault(degree);

    /// <inheritdoc />
    public EmployeeEducationTypeConstant? GetEducationType(EducationTypeId typeId) => _educationTypes.Value.GetValueOrDefault(typeId.Value);

    /// <inheritdoc />
    public AgiConstant? GetAgi(int agiId) => _agiOptions.Value.GetValueOrDefault(agiId);

    private static Lazy<FrozenDictionary<int, T>> Index<T>(Func<IReadOnlyList<T>> items, Func<T, int> key)
        => new(() => items().ToDictionary(key).ToFrozenDictionary());
}
