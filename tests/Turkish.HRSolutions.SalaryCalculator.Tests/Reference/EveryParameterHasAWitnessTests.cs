using System.Globalization;
using System.Text.Json.Nodes;
using Turkish.HRSolutions.SalaryCalculator.Common.Exceptions;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Configuration;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;
using Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Providers;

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
        var unnoticed = await FindUnnoticedAsync(
            "year-constants.json",
            static (path, calculator) => calculator.WithCustomYearProvider(YearParameterProvider.FromFile(path)));

        await Assert.That(unnoticed).IsEmpty();
    }

    [Test]
    public async Task EveryNumber_Of_TheConstants_Should_HaveAWitness()
    {
        var unnoticed = await FindUnnoticedAsync(
            "calculation-constants.json",
            static (path, calculator) => calculator.WithCustomConstantsProvider(CalculationConstantsProvider.FromFile(path)));

        await Assert.That(unnoticed).IsEmpty();
    }

    private static async Task<List<string>> FindUnnoticedAsync(string file, Action<string, IStandaloneCalculatorConfigurator> use)
    {
        var text = new EmbeddedParameterSource(file).ReadText().Value;
        var root = JsonNode.Parse(text)!;
        var unnoticed = new List<string>();

        foreach (var number in Numbers(root).Where(static number => !HasNoEffect(number)).ToList())
        {
            var original = number.GetValue<decimal>();
            var path = number.GetPath();
            var holder = number.Parent!;
            var key = number.GetPropertyName();

            var scaled = original == 0m ? 0.01m : original * 1.01m;
            if (!await IsNoticedAsync(scaled).ConfigureAwait(false) || !await IsNoticedAsync(original + 1m).ConfigureAwait(false))
            {
                unnoticed.Add(string.Create(CultureInfo.InvariantCulture, $"{path} = {original}"));
            }

            holder[key] = original;

            async Task<bool> IsNoticedAsync(decimal changed)
            {
                holder[key] = changed;
                using var temporary = await TemporaryFile.CreateAsync(root.ToJsonString()).ConfigureAwait(false);
                return IsNoticed(temporary.Path, use);
            }
        }

        return unnoticed;
    }

    private static bool IsNoticed(string path, Action<string, IStandaloneCalculatorConfigurator> use)
    {
        try
        {
            var calculator = SalaryCalculatorBuilder.Create(config =>
            {
                _ = config.UseEmbeddedResources();
                use(path, config);
            });

            return Array.Exists(Witnesses, witness => witness.Differences(calculator.Calculate(witness.Request)).Any());
        }
        catch (SalaryCalculatorConfigurationException)
        {
            // The file is refused, for example because a year now exists twice. That is the best answer.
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

        // The nearest number of children counts, so another first or last entry gives the same rate; the last key is free.
        "$.AGI_OPTIONS[0].children" or "$.AGI_OPTIONS[11].children" or "$.AGI_OPTIONS[11].id" => true,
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
