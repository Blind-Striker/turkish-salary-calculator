using System.Collections.Immutable;
using System.Diagnostics.Contracts;
using System.Globalization;
using System.Runtime.InteropServices;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// The months of a year that are not all the same: a raise, a month with fewer worked days, work that starts in the middle of the
/// year.
/// </summary>
/// <remarks>
/// Every method returns a new plan and leaves this one as it is. The order of the calls does not matter: <see cref="Only"/> wins
/// over <see cref="From"/>. When the same method names a month twice, the last call counts. The plan reduces nothing by itself:
/// more R&amp;D days than worked days are an error of the calculation.
/// </remarks>
/// <example>
/// <code>
/// var plan = MonthPlan.All(60_000m)
///     .From(MonthsOfYear.July, 75_000m)
///     .Only(MonthsOfYear.March, workedDays: 20);
/// </code>
/// </example>
public sealed class MonthPlan
{
    private readonly MonthlyInput _all;
    private readonly ImmutableArray<MonthChange> _from;
    private readonly ImmutableArray<MonthChange> _only;

    private MonthPlan(MonthlyInput all, ImmutableArray<MonthChange> from, ImmutableArray<MonthChange> only)
    {
        _all = all;
        _from = from;
        _only = only;
    }

    /// <summary>Starts a plan in which every month is the same.</summary>
    /// <param name="salary">The monthly amount in TRY: gross, desired net or total employer cost, as the calculation says.</param>
    /// <param name="workedDays">The worked days of a month, 0 to 30.</param>
    /// <param name="rndDays">The R&amp;D days among the worked days.</param>
    [Pure]
    public static MonthPlan All(decimal salary, int workedDays = 30, int rndDays = 0) => new(new MonthlyInput(default, salary, workedDays, rndDays), [], []);

    /// <summary>Changes a month and all that follow, until December or the next change. What is left out keeps its value.</summary>
    /// <param name="month">The first month with the new values.</param>
    /// <param name="salary">The new monthly amount in TRY.</param>
    /// <param name="workedDays">The new worked days of a month, 0 to 30.</param>
    /// <param name="rndDays">The new R&amp;D days among the worked days.</param>
    [Pure]
    public MonthPlan From(MonthsOfYear month, decimal? salary = null, int? workedDays = null, int? rndDays = null)
        => new(_all, [.. _from, new MonthChange(month, salary, workedDays, rndDays)], _only);

    /// <summary>Changes one month and none after it. What is left out keeps the value that the month has.</summary>
    /// <param name="month">The month.</param>
    /// <param name="salary">The amount of this month in TRY.</param>
    /// <param name="workedDays">The worked days of this month, 0 to 30.</param>
    /// <param name="rndDays">The R&amp;D days among the worked days of this month.</param>
    [Pure]
    public MonthPlan Only(MonthsOfYear month, decimal? salary = null, int? workedDays = null, int? rndDays = null)
        => new(_all, _from, [.. _only, new MonthChange(month, salary, workedDays, rndDays)]);

    /// <summary>Makes the twelve months.</summary>
    /// <returns>January to December, or an error for each change whose month is not set.</returns>
    [Pure]
    public Result<IReadOnlyList<MonthlyInput>> ToMonths()
    {
        var errors = new List<Error>();
        CheckMonths(nameof(From), _from, errors);
        CheckMonths(nameof(Only), _only, errors);
        if (errors.Count > 0)
        {
            return Result<IReadOnlyList<MonthlyInput>>.Failure(errors);
        }

        var months = new MonthlyInput[MonthsOfYear.AllMonths.Count];
        var current = _all;
        for (var i = 0; i < months.Length; i++)
        {
            var month = MonthsOfYear.AllMonths[i];
            current = Apply(_from, month, current);
            var input = Apply(_only, month, current);
            months[i] = new MonthlyInput(month, input.Salary, input.WorkedDays, input.RnDDays);
        }

        return Result<IReadOnlyList<MonthlyInput>>.Success(ImmutableCollectionsMarshal.AsImmutableArray(months));
    }

    private static MonthlyInput Apply(ImmutableArray<MonthChange> changes, MonthsOfYear month, MonthlyInput input)
    {
        foreach (var change in changes)
        {
            if (change.Month == month)
            {
                input = change.ApplyTo(input);
            }
        }

        return input;
    }

    private static void CheckMonths(string method, ImmutableArray<MonthChange> changes, List<Error> errors)
    {
        for (var i = 0; i < changes.Length; i++)
        {
            if (changes[i].Month.IsDefault)
            {
                errors.Add(Error.Validation(
                    ErrorCode.InvalidMonthOrder,
                    string.Create(CultureInfo.InvariantCulture, $"The month plan needs a month in every change, but {method} number {i + 1} has none."),
                    string.Create(CultureInfo.InvariantCulture, $"{method}[{i}].month"),
                    changes[i].Month));
            }
        }
    }
}
