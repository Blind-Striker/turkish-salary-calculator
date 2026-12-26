using TUnit.Assertions.Enums;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Unit.Infrastructure.Providers;

public sealed class YearParameterProviderTests
{
    private const string ValidJson = """
                                     {
                                       "yearParameters": [
                                         {
                                           "year": 2026,
                                           "minGrossWages": [
                                             { "startMonth": 1, "amount": 30000.0, "SGKCeil": 270000.0 }
                                           ],
                                           "minWageEmployeeTaxExemption": true,
                                           "taxSlices": [
                                             { "rate": 0.15, "ceil": 190000 },
                                             { "rate": 0.2, "ceil": null }
                                           ],
                                           "disabledMonthlyIncomeTaxDiscountBases": []
                                         }
                                       ]
                                     }
                                     """;

    [Test]
    public async Task Embedded_Should_Contain_Every_Supported_Year_In_Order()
    {
        var provider = YearParameterProvider.Embedded;

        await Assert.That(provider.LoadErrors).IsEmpty();
        await Assert.That(provider.AvailableYears).IsEquivalentTo(Enumerable.Range(2016, 11), CollectionOrdering.Matching);
        await Assert.That(provider.GetParameter(2026)!.Year).IsEqualTo(2026);
        await Assert.That(provider.HasYear(2026)).IsTrue();
    }

    [Test]
    public async Task GetParameter_Should_ReturnNull_When_YearDoesNotExist()
    {
        await Assert.That(YearParameterProvider.Embedded.GetParameter(1900)).IsNull();
        await Assert.That(YearParameterProvider.Embedded.HasYear(1900)).IsFalse();
    }

    [Test]
    public async Task FromFile_Should_ReadTheFile_When_ItIsValid()
    {
        using var file = await TemporaryFile.CreateAsync(ValidJson);
        var provider = YearParameterProvider.FromFile(file.Path);

        await Assert.That(provider.LoadErrors).IsEmpty();
        await Assert.That(provider.AvailableYears).Count().IsEqualTo(1);
        await Assert.That(provider.GetParameter(2026)!.MinGrossWages[0].Amount).IsEqualTo(30_000m);
    }

    [Test]
    public async Task FromFile_Should_ThrowArgumentException_When_PathIsEmpty()
    {
        await Assert.That(() => YearParameterProvider.FromFile("")).Throws<ArgumentException>();
    }

    [Test]
    public async Task FromFile_Should_NameTheMissingFile_And_HaveNoYears()
    {
        var provider = YearParameterProvider.FromFile("missing-years.json");

        var error = await Assert.That(provider.LoadErrors).HasSingleItem();

        await Assert.That(error.Code).IsEqualTo(ErrorCode.ConfigurationFileNotFound);
        await Assert.That(error.Message).Contains("missing-years.json");
        await Assert.That(provider.GetParameter(2026)).IsNull();
        await Assert.That(provider.AvailableYears).IsEmpty();
    }

    [Test]
    [Arguments(" ", ErrorCode.ConfigurationFileEmpty)]
    [Arguments("{ not json", ErrorCode.JsonDeserializationFailed)]
    [Arguments("null", ErrorCode.JsonDeserializationFailed)]
    [Arguments("{}", ErrorCode.JsonDeserializationFailed)]
    public async Task FromFile_Should_SayWhy_When_TheFileHasNoParameters(string content, ErrorCode expected)
    {
        using var file = await TemporaryFile.CreateAsync(content);

        var error = await Assert.That(YearParameterProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Code).IsEqualTo(expected);
        await Assert.That(error.Message).Contains(file.Path);
    }

    [Test]
    [Arguments("\"rate\": 0.2, ", "", "rate")]
    [Arguments("\"rate\": 0.2, ", "\"rate\": null, ", "rate")]
    [Arguments("\"yearParameters\": [", "\"yearParameters\": [ null, ", "yearParameters")]
    [Arguments("\"taxSlices\": [", "\"taxSlices\": [ null, ", "taxSlices of 2026")]
    [Arguments("\"ceil\": 190000", "\"ceil\": null", "twice")]
    [Arguments("{ \"startMonth\": 1, \"amount\": 30000.0, \"SGKCeil\": 270000.0 }", "", "minGrossWages of 2026")]
    [Arguments("\"minGrossWages\": [", "\"minGrossWages\": [ { \"startMonth\": 0, \"amount\": 1, \"SGKCeil\": 1 }, ", "latest")]
    public async Task FromFile_Should_RefuseAFileWithAGap_When_APayrollWouldBeWrong(string text, string replacement, string expected)
    {
        using var file = await TemporaryFile.CreateAsync(ValidJson.Replace(text, replacement, StringComparison.Ordinal));

        var error = await Assert.That(YearParameterProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Message).Contains(expected);
        await Assert.That(error.Message).Contains(file.Path);
    }

    /// <summary>With brackets in the wrong order the tax was too low, and nothing said so.</summary>
    [Test]
    [Arguments("""{ "rate": 0.15, "ceil": 450000 }, { "rate": 0.2, "ceil": 400000 }, { "rate": 0.4, "ceil": null }""")]
    [Arguments("""{ "rate": 0.15, "ceil": null }, { "rate": 0.2, "ceil": 400000 }""")]
    [Arguments("""{ "rate": 0.15, "ceil": 190000 }, { "rate": 0.2, "ceil": 400000 }""")]
    [Arguments("""{ "rate": 0.15, "ceil": 0 }, { "rate": 0.2, "ceil": null }""")]
    public async Task FromFile_Should_RefuseBrackets_When_TheyDoNotRiseToOneOpenEnd(string brackets)
    {
        var start = ValidJson.IndexOf("\"taxSlices\": [", StringComparison.Ordinal);
        var end = start + ValidJson[start..].IndexOf(']', StringComparison.Ordinal);
        using var file = await TemporaryFile.CreateAsync(ValidJson[..start] + "\"taxSlices\": [" + brackets + ValidJson[end..]);

        var error = await Assert.That(YearParameterProvider.FromFile(file.Path).LoadErrors).HasSingleItem();

        await Assert.That(error.Message).Contains("rising limits");
    }
}
