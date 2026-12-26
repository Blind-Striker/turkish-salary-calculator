using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Support;

/// <summary>
/// The text of the two parameter files that ship with the library, and the same text with one change.
/// </summary>
internal static class ParameterJson
{
    public const string YearsFile = "year-constants.json";
    public const string ConstantsFile = "calculation-constants.json";

    public static string Read(string file) => Encoding.UTF8.GetString(new EmbeddedParameterSource(file).Read().Value);

    /// <summary>
    /// Replaces the value at a path such as <c>$.yearParameters[0].year</c> by other JSON.
    /// </summary>
    public static string Change(string file, string path, string value)
    {
        ArgumentNullException.ThrowIfNull(path);

        var root = JsonNode.Parse(Read(file))!;
        var steps = new StringBuilder(path).Replace("[", ".[").ToString().Split('.');
        var parent = steps.Skip(1).Take(steps.Length - 2).Aggregate(root, static (node, step) => IndexOf(step) is { } index ? node[index]! : node[step]!);

        if (IndexOf(steps[^1]) is { } last)
        {
            parent[last] = JsonNode.Parse(value);
        }
        else
        {
            parent[steps[^1]] = JsonNode.Parse(value);
        }

        return root.ToJsonString();
    }

    private static int? IndexOf(string step) => step[0] == '[' ? int.Parse(step[1..^1], CultureInfo.InvariantCulture) : null;
}
