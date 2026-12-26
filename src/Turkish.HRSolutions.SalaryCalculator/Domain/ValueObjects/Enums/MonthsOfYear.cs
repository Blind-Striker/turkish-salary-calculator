namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

/// <summary>
/// A calendar month.
/// </summary>
public readonly struct MonthsOfYear : IEquatable<MonthsOfYear>, IComparable<MonthsOfYear>, IComparable
{
    /// <summary>January.</summary>
    public static readonly MonthsOfYear January = new(1);
    /// <summary>February.</summary>
    public static readonly MonthsOfYear February = new(2);
    /// <summary>March.</summary>
    public static readonly MonthsOfYear March = new(3);
    /// <summary>April.</summary>
    public static readonly MonthsOfYear April = new(4);
    /// <summary>May.</summary>
    public static readonly MonthsOfYear May = new(5);
    /// <summary>June.</summary>
    public static readonly MonthsOfYear June = new(6);
    /// <summary>July.</summary>
    public static readonly MonthsOfYear July = new(7);
    /// <summary>August.</summary>
    public static readonly MonthsOfYear August = new(8);
    /// <summary>September.</summary>
    public static readonly MonthsOfYear September = new(9);
    /// <summary>October.</summary>
    public static readonly MonthsOfYear October = new(10);
    /// <summary>November.</summary>
    public static readonly MonthsOfYear November = new(11);
    /// <summary>December.</summary>
    public static readonly MonthsOfYear December = new(12);

    /// <summary>
    /// Gets all months in order from January to December.
    /// </summary>
    public static IReadOnlyList<MonthsOfYear> AllMonths { get; } =
    [
        January, February, March, April, May, June,
        July, August, September, October, November, December,
    ];

    private static readonly string[] Names =
    [
        string.Empty, "January", "February", "March", "April", "May", "June",
        "July", "August", "September", "October", "November", "December",
    ];

    private MonthsOfYear(short number) => Number = number;

    /// <summary>
    /// The English name of the month, or an empty text for a default value.
    /// </summary>
    public string Name => Names[Number];

    /// <summary>
    /// The number of the month, 1 for January to 12 for December. A default value has 0.
    /// </summary>
    public short Number { get; }

    /// <summary>
    /// The English name of the season, or an empty text for a default value.
    /// </summary>
    public string Season => Number switch
    {
        0 => string.Empty,
        12 or <= 2 => "Winter",
        <= 5 => "Spring",
        <= 8 => "Summer",
        _ => "Autumn",
    };

    /// <summary>
    /// Whether no month was set. A calculation refuses such a value.
    /// </summary>
    public bool IsDefault => Number == 0;

    /// <summary>Whether the two values are the same month.</summary>
    public static bool operator ==(MonthsOfYear left, MonthsOfYear right)
    {
        return left.Equals(right);
    }

    /// <summary>Whether the two values are different months.</summary>
    public static bool operator !=(MonthsOfYear left, MonthsOfYear right)
    {
        return !(left == right);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
    {
        return obj is MonthsOfYear other && Equals(other);
    }

    /// <inheritdoc />
    public bool Equals(MonthsOfYear other) => Number == other.Number;

    /// <inheritdoc />
    public override int GetHashCode() => Number;

    /// <inheritdoc />
    public override string ToString() => Name;

    /// <inheritdoc />
    public int CompareTo(MonthsOfYear other) => Number.CompareTo(other.Number);

    /// <inheritdoc />
    public int CompareTo(object? obj) => obj is MonthsOfYear other ? CompareTo(other) : 1;

    /// <summary>Whether <paramref name="left"/> is before <paramref name="right"/>.</summary>
    public static bool operator <(MonthsOfYear left, MonthsOfYear right) => left.Number < right.Number;

    /// <summary>Whether <paramref name="left"/> is after <paramref name="right"/>.</summary>
    public static bool operator >(MonthsOfYear left, MonthsOfYear right) => left.Number > right.Number;

    /// <summary>Whether <paramref name="left"/> is the same month as or before <paramref name="right"/>.</summary>
    public static bool operator <=(MonthsOfYear left, MonthsOfYear right) => left.Number <= right.Number;

    /// <summary>Whether <paramref name="left"/> is the same month as or after <paramref name="right"/>.</summary>
    public static bool operator >=(MonthsOfYear left, MonthsOfYear right) => left.Number >= right.Number;
}
