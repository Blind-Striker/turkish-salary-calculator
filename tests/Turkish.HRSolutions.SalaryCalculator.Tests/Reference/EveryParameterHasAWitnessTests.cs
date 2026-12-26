using System.Globalization;
using System.Text.Json.Nodes;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Tests.Support;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Reference;

/// <summary>
/// The test of the tests. It changes every number of the parameter files, one at a time, and expects that a witness notices:
/// an example of the law or a public calculator. A number that nobody notices could be wrong today. That a noticed number is
/// right follows from the witnesses, not from this test.
/// </summary>
public sealed class EveryParameterHasAWitnessTests
{
    private static readonly IWitness[] Witnesses =
    [
        .. LawExamples.All().Select(static witness => witness()),
        .. LawExamples.Refusals().Select(static witness => witness()),
        .. ReferenceScenario.All().Select(static witness => witness()),
        .. RnDReferenceScenario.All().Select(static witness => witness()),
    ];

    [Test]
    public async Task EveryNumber_Of_TheYears_Should_HaveAWitness()
    {
        var constants = ParameterJson.Read(ParameterJson.ConstantsFile);

        var unnoticed = FindUnnoticed(ParameterJson.YearsFile, years => SalaryParameters.FromJson(years, constants));

        await Assert.That(unnoticed).IsEmpty();
    }

    [Test]
    public async Task EveryNumber_Of_TheConstants_Should_HaveAWitness()
    {
        var years = ParameterJson.Read(ParameterJson.YearsFile);

        var unnoticed = FindUnnoticed(ParameterJson.ConstantsFile, constants => SalaryParameters.FromJson(years, constants));

        await Assert.That(unnoticed).IsEmpty();
    }

    private static List<string> FindUnnoticed(string file, Func<string, SalaryParameters> read)
    {
        var root = JsonNode.Parse(ParameterJson.Read(file))!;
        var unnoticed = new List<string>();

        foreach (var number in Numbers(root).Where(static number => !HasNoEffect(number)).ToList())
        {
            var original = number.GetValue<decimal>();
            var path = number.GetPath();
            var holder = number.Parent!;
            var key = number.GetPropertyName();

            var scaled = original == 0m ? 0.01m : original * 1.01m;
            if (!IsNoticedAs(scaled) || !IsNoticedAs(original + 1m))
            {
                unnoticed.Add(string.Create(CultureInfo.InvariantCulture, $"{path} = {original}"));
            }

            holder[key] = original;

            bool IsNoticedAs(decimal changed)
            {
                holder[key] = changed;
                return IsNoticed(root.ToJsonString(), read);
            }
        }

        return unnoticed;
    }

    private static bool IsNoticed(string text, Func<string, SalaryParameters> read)
    {
        try
        {
            var calculator = SalaryCalculatorBuilder.Create(read(text));

            return Array.Exists(Witnesses, witness => witness.Differences(calculator.Calculate(witness.Request)).Any());
        }
        catch (SalaryCalculatorConfigurationException)
        {
            // The parameters are refused, for example because a year now exists twice. That is the best answer.
            return true;
        }
    }

    /// <summary>Numbers that no amount depends on.</summary>
    private static bool HasNoEffect(JsonValue number) => number.GetPath() switch
    {
        // Positions and keys of lists that a form shows.
        var path when path.EndsWith(".order", StringComparison.Ordinal) || (path.StartsWith("$.DISABILITY_OPTIONS", StringComparison.Ordinal) && path.EndsWith(".id", StringComparison.Ordinal)) => true,

        // No request has between zero and one worked day.
        var path when path.EndsWith(".minWorkedDays", StringComparison.Ordinal) => number.GetValue<int>() == 0,

        // January is the first month of the year, so nobody has left the lowest bracket with the minimum wage.
        "$.CALCULATION_CONSTANTS.additionalAgi[2].firstMonth" => true,

        // The last key is free.
        "$.AGI_OPTIONS[11].id" => true,
        _ => false,
    };

    private static IEnumerable<JsonValue> Numbers(JsonNode? node) => node switch
    {
        JsonObject properties => properties.SelectMany(static property => Numbers(property.Value)),
        JsonArray items => items.SelectMany(static item => Numbers(item)),
        JsonValue value when value.TryGetValue<decimal>(out _) => [value],
        _ => [],
    };
}
