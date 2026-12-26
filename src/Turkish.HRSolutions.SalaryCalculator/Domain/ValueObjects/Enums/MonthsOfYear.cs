namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;

/// <summary>
/// A calendar month.
/// </summary>
public readonly struct MonthsOfYear : IEquatable<MonthsOfYear>, IComparable<MonthsOfYear>, IComparable
{
    /// <summary>January.</summary>
    public static readonly MonthsOfYear January = new("January", 1, "Winter");
    /// <summary>February.</summary>
    public static readonly MonthsOfYear February = new("February", 2, "Winter");
    /// <summary>March.</summary>
    public static readonly MonthsOfYear March = new("March", 3, "Spring");
    /// <summary>April.</summary>
    public static readonly MonthsOfYear April = new("April", 4, "Spring");
    /// <summary>May.</summary>
    public static readonly MonthsOfYear May = new("May", 5, "Spring");
    /// <summary>June.</summary>
    public static readonly MonthsOfYear June = new("June", 6, "Summer");
    /// <summary>July.</summary>
    public static readonly MonthsOfYear July = new("July", 7, "Summer");
    /// <summary>August.</summary>
    public static readonly MonthsOfYear August = new("August", 8, "Summer");
    /// <summary>September.</summary>
    public static readonly MonthsOfYear September = new("September", 9, "Autumn");
    /// <summary>October.</summary>
    public static readonly MonthsOfYear October = new("October", 10, "Autumn");
    /// <summary>November.</summary>
    public static readonly MonthsOfYear November = new("November", 11, "Autumn");
    /// <summary>December.</summary>
    public static readonly MonthsOfYear December = new("December", 12, "Winter");

    /// <summary>
    /// Gets all months in order from January to December.
    /// </summary>
    public static IReadOnlyList<MonthsOfYear> AllMonths { get; } =
    [
        January, February, March, April, May, June,
        July, August, September, October, November, December,
    ];

    /// <summary>
    /// Gets the name.
    /// </summary>
    /// <value>The name.</value>
    public string Name { get; }

    /// <summary>
    /// Gets the index.
    /// </summary>
    /// <value>The index.</value>
    public short Number { get; }

    /// <summary>
    /// Gets the season.
    /// </summary>
    /// <value>The season.</value>
    public string Season { get; }

    /// <summary>
    /// Gets a value indicating whether this <see cref="MonthsOfYear"/> is default.
    /// </summary>
    /// <value><c>true</c> if is default; otherwise, <c>false</c>.</value>
    public readonly bool IsDefault => Name == null && Number == 0 && string.Equals(Season, b: null, StringComparison.Ordinal);

    /// <summary>
    /// Initializes a new instance of the <see cref="MonthsOfYear"/> struct.
    /// </summary>
    /// <param name="name">Name.</param>
    /// <param name="number">Index.</param>
    /// <param name="season">Season.</param>
    private MonthsOfYear(string name, short number, string season)
    {
        Name = name;
        Number = number;
        Season = season;
    }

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
    public bool Equals(MonthsOfYear other)
    {
        return string.Equals(Name, other.Name, StringComparison.Ordinal)
               && Number == other.Number
               && string.Equals(Season, other.Season, StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Number, Season);
    }

    /// <inheritdoc />
    public override string ToString() => Name ?? string.Empty;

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
