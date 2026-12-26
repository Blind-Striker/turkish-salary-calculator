using System.Collections.Frozen;
using System.Collections.Immutable;
using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

/// <summary>
/// The minimum wages, tax brackets and disability deductions of each year, read once from <c>year-constants.json</c>.
/// </summary>
public sealed class YearParameterProvider : IYearParameterProvider
{
    private readonly Lazy<Result<YearParameters>> _file;
    private readonly Lazy<FrozenDictionary<int, YearParameter>> _years;
    private readonly Lazy<IReadOnlyList<int>> _availableYears;

    private YearParameterProvider(IParameterSource source)
    {
        _file = new Lazy<Result<YearParameters>>(() => new JsonLoader(source).Load(SalaryCalculatorJsonContext.Default.YearParameters));
        _years = new Lazy<FrozenDictionary<int, YearParameter>>(
            () => (Years.IsDefault ? [] : Years).ToDictionary(static year => year.Year).ToFrozenDictionary());
        _availableYears = new Lazy<IReadOnlyList<int>>(() => [.. _years.Value.Keys.Order()]);
    }

    /// <summary>
    /// The parameters that ship with the library. Every calculator without a file of its own shares them.
    /// </summary>
    public static YearParameterProvider Embedded { get; } = new(new EmbeddedParameterSource("year-constants.json"));

    /// <inheritdoc />
    public IReadOnlyList<Error> LoadErrors => _file.Value.Errors;

    /// <inheritdoc />
    public IReadOnlyList<int> AvailableYears => _availableYears.Value;

    /// <summary>The years as they stand in the file, or an array that was never set when the file could not be read.</summary>
    internal ImmutableArray<YearParameter> Years => _file.Value.GetValueOrDefault()?.Parameters ?? default;

    /// <summary>
    /// Uses a parameter file of your own. The file is read at the first question, and only once.
    /// </summary>
    /// <param name="path">The path of a file with the structure of <c>year-constants.json</c>.</param>
    /// <returns>The provider. <see cref="LoadErrors"/> says whether the file could be read.</returns>
    public static YearParameterProvider FromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        return new YearParameterProvider(new FileParameterSource(path));
    }

    /// <inheritdoc />
    public YearParameter? GetParameter(int year) => _years.Value.GetValueOrDefault(year);

    /// <inheritdoc />
    public bool HasYear(int year) => _years.Value.ContainsKey(year);
}
