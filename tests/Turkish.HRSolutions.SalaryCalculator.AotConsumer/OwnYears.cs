using Turkish.HRSolutions.SalaryCalculator.Application.Providers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.AotConsumer;

/// <summary>
/// A provider that dependency injection creates by its type, which a trimmed program can lose.
/// </summary>
internal sealed class OwnYears : IYearParameterProvider
{
    public IReadOnlyList<int> AvailableYears => [2026];

    public YearParameter? GetParameter(int year) => HasYear(year) ? YearParameterProvider.Embedded.GetParameter(year) : null;

    public bool HasYear(int year) => year == 2026;
}
