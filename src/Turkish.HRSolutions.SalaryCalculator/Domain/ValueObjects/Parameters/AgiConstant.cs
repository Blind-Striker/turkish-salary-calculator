using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

/// <summary>
/// A minimum living allowance (AGI) rate for one family situation.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Text">The display name in Turkish.</param>
/// <param name="Type">The situation of the spouse.</param>
/// <param name="Children">The number of children.</param>
/// <param name="Equality">"Eq" when the number of children must match, "Gte" when it is a minimum.</param>
/// <param name="Rate">The share of the minimum wage on which the allowance is computed.</param>
public sealed record AgiConstant(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("text")] string Text,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("children")] int Children,
    [property: JsonPropertyName("equality")] string Equality,
    [property: JsonPropertyName("rate")] decimal Rate)
{
    /// <summary>
    /// Whether the rate applies to this number of children.
    /// </summary>
    internal bool Covers(int numberOfChildren) => Equality switch
    {
        "Eq" => numberOfChildren == Children,
        "Gt" => numberOfChildren > Children,
        "Gte" => numberOfChildren >= Children,
        "Lt" => numberOfChildren < Children,
        "Lte" => numberOfChildren <= Children,
        _ => false,
    };
}
