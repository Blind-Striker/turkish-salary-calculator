using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Collects every fault of the parameters, so that the caller can correct all of them at once.
/// </summary>
internal sealed class ParameterFaults
{
    private List<Error>? _errors;

    public IReadOnlyList<Error> Errors => _errors ?? (IReadOnlyList<Error>)[];

    public void Add(Error error) => (_errors ??= []).Add(error);

    public void Add(in ParameterPlace place, string rule, string value)
        => Add(Error.Configuration(ErrorCode.InvalidParameter, $"{place}: {rule}, but it is {value}."));

    /// <exception cref="SalaryCalculatorConfigurationException">There is a fault. The exception names all of them.</exception>
    public void ThrowIfAny()
    {
        if (_errors is null)
        {
            return;
        }

        throw new SalaryCalculatorConfigurationException(
            "The salary parameters cannot be used: " + string.Join("; ", _errors.Select(static error => $"{error.Code}: {error.Message}")),
            [.. _errors],
            _errors.Find(static error => error.Exception is not null)?.Exception);
    }

    public void Require(bool isRight, in ParameterPlace place, string rule, decimal? value)
    {
        if (!isRight)
        {
            Add(place, rule, value?.ToString(CultureInfo.InvariantCulture) ?? "null");
        }
    }

    public void Require(bool isRight, in ParameterPlace place, string rule, string? value)
    {
        if (!isRight)
        {
            Add(place, rule, value ?? "null");
        }
    }

    public void RequireRate(in ParameterPlace place, decimal rate) => Require(rate is >= 0m and < 1m, place, "must be at least 0 and below 1", rate);

    public void RequireText(in ParameterPlace place, string? text) => Require(text is not null, place, "must be a text", text);

    /// <summary>
    /// Whether the list has entries and none of them is null. Otherwise the other rules about the list have no subject.
    /// </summary>
    public bool RequireEntries<T>(in ParameterPlace list, ReadOnlySpan<T> entries)
        where T : class
    {
        Require(!entries.IsEmpty, list, "must have an entry", "empty");

        return !entries.IsEmpty && RequireNoGap(list, entries);
    }

    /// <summary>Whether no entry of the list is null.</summary>
    public bool RequireNoGap<T>(in ParameterPlace list, ReadOnlySpan<T> entries)
        where T : class
    {
        var isComplete = true;

        for (var i = 0; i < entries.Length; i++)
        {
            Require(entries[i] is not null, list.Entry(i), "must have a value", value: (string?)null);
            isComplete &= entries[i] is not null;
        }

        return isComplete;
    }

    /// <summary>Refuses a key that stands twice, and each required key that is missing.</summary>
    public void RequireKeys<T>(in ParameterPlace list, string name, ReadOnlySpan<T> entries, Func<T, int> keyOf, ReadOnlySpan<int> required)
        where T : class
    {
        for (var i = 0; i < entries.Length; i++)
        {
            var key = keyOf(entries[i]);
            Require(ParameterLookup.Find(entries[..i], keyOf, key) is null, list.Entry(i).At(name), "must not stand twice in the list", key);
        }

        foreach (var key in required)
        {
            if (ParameterLookup.Find(entries, keyOf, key) is null)
            {
                Add(list, string.Create(CultureInfo.InvariantCulture, $"must have an entry with the {name} {key}"), "missing");
            }
        }
    }
}
