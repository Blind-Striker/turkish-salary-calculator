using System.Globalization;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Collects every fault of the parameters, so that the caller can correct all of them at once.
/// </summary>
internal sealed class ParameterFaults
{
    private List<Error>? _errors;

    public IReadOnlyList<Error> Errors => _errors ?? (IReadOnlyList<Error>)[];

    public void Add(in ParameterPlace place, string rule, string value)
        => (_errors ??= []).Add(Error.Configuration(ErrorCode.InvalidParameter, $"{place}: {rule}, but it is {value}."));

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
    public void RequireKeys<T>(in ParameterPlace list, string name, ReadOnlySpan<T> entries, Func<T, int> key, ReadOnlySpan<int> required)
    {
        for (var i = 0; i < entries.Length; i++)
        {
            Require(!Contains(entries[..i], key, key(entries[i])), list.Entry(i).At(name), "must not stand twice in the list", key(entries[i]));
        }

        foreach (var each in required)
        {
            if (!Contains(entries, key, each))
            {
                Add(list, string.Create(CultureInfo.InvariantCulture, $"must have an entry with the {name} {each}"), "missing");
            }
        }
    }

    private static bool Contains<T>(ReadOnlySpan<T> entries, Func<T, int> key, int value)
    {
        foreach (var entry in entries)
        {
            if (key(entry) == value)
            {
                return true;
            }
        }

        return false;
    }
}
