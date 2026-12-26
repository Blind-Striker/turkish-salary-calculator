using Turkish.HRSolutions.Tools.Tests.RepositoryGates.Support;

namespace Turkish.HRSolutions.Tools.Tests.RepositoryGates;

public sealed class MirrorGuardTests
{
    [Test]
    [Arguments("tests/Turkish.HRSolutions.Tools.Tests/Wrong/XTests.cs", "tools/Turkish.HRSolutions.Tools/", "Right")]
    [Arguments("tests/Turkish.HRSolutions.SalaryCalculator.Tests/Unit/Wrong/XTests.cs", "src/Turkish.HRSolutions.SalaryCalculator/", "Unit/Right")]
    [Arguments("tests/Turkish.HRSolutions.SalaryCalculator.Tests/Right/XTests.cs", "src/Turkish.HRSolutions.SalaryCalculator/", "Unit/Right")]
    [Arguments("tests/Turkish.HRSolutions.SalaryCalculator.Tests/XTests.cs", "src/Turkish.HRSolutions.SalaryCalculator/", "Unit/Right")]
    public async Task MirrorGuard_Should_Report_A_Hit(string test, string source, string expected)
    {
        var corpus = await new RepositoryGateScenario().WithFile(test, "// contents do not select a subject")
            .WithFile(source + "Internal/Right/Internal/X.Part.cs")
            .WithFile(source + "Right/X.Other.cs").CorpusAsync();

        await Assert.That(MirrorGuard.Find(corpus).Select(static site => site.ToString()))
            .Contains($"{test}:1: Mirror: {MirrorGuard.Text} Expected folder '{expected}'.");
    }

    [Test]
    [Arguments("Right", "Right", "Right")]
    [Arguments("Wrong", "Right", "Other")]
    public async Task MirrorGuard_Should_Ignore_Nonmatching_Source(string testFolder, string firstHome, string secondHome)
    {
        var corpus = await new RepositoryGateScenario().WithFile($"tests/Turkish.HRSolutions.Tools.Tests/{testFolder}/XTests.cs")
            .WithFile($"tools/Turkish.HRSolutions.Tools/{firstHome}/X.cs")
            .WithFile($"tools/Turkish.HRSolutions.Tools/{secondHome}/X.Part.cs")
            .WithFile("tests/Turkish.HRSolutions.Tools.Tests/UnknownTests.cs", "var s = \"XTests.cs\";").CorpusAsync();

        await Assert.That(MirrorGuard.Find(corpus)).IsEmpty();
    }

    [Test]
    public async Task MirrorGuard_Should_Report_A_Hit_When_Only_The_Test_Folder_Has_Internal()
    {
        var corpus = await new RepositoryGateScenario().WithFile("tests/Turkish.HRSolutions.SalaryCalculator.Tests/Unit/Internal/XTests.cs")
            .WithFile("src/Turkish.HRSolutions.SalaryCalculator/Internal/X.cs").CorpusAsync();

        await Assert.That(MirrorGuard.Find(corpus).Select(static site => site.Detail)).Contains($"{MirrorGuard.Text} Expected folder 'Unit'.");
    }
}
