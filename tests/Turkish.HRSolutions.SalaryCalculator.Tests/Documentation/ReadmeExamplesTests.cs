using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Testably.Abstractions;
using TUnit.Assertions.Enums;
using Turkish.HRSolutions.SalaryCalculator.Tests.Support;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Documentation;

/// <summary>
/// The C# examples of README.md, compiled and run. Each stands between the lines "README" and "end", in the order of the
/// document; a test fails when an example changes in one place only.
/// </summary>
public sealed partial class ReadmeExamplesTests
{
    private static readonly RealFileSystem FileSystem = new();

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    public async Task Every_example_of_the_README_Should_Be_Here_In_The_Same_Words()
    {
        var readme = await ReadAsync("README.md");
        var source = await ReadAsync("ReadmeExamplesTests.cs");

        var inReadme = ReadmeBlock().Matches(readme).Cast<Match>().Select(match => WithoutUsings(match.Groups["code"].Value)).Where(code => code.Length > 0);
        var inSource = SourceBlock().Matches(source).Cast<Match>().Select(match => WithoutUsings(match.Groups["code"].Value));

        await Assert.That(string.Join("\n---\n", inReadme)).IsEqualTo(string.Join("\n---\n", inSource));
    }

    [Test]
    public async Task Every_namespace_in_the_README_Should_Exist()
    {
        var named = UsingLine().Matches(await ReadAsync("README.md")).Cast<Match>().Select(match => match.Groups["name"].Value).Distinct(StringComparer.Ordinal);
        var existing = typeof(ISalaryCalculator).Assembly.GetExportedTypes().Select(type => type.Namespace);

        await Assert.That(named.Except(existing, StringComparer.Ordinal)).IsEmpty();
    }

    [Test]
    public async Task Every_amount_in_the_README_Should_Be_Calculated()
    {
        var months = Calculator.UseGrossToNet().ForYear(2026).Calculate(60_000m).Value.MonthlyBreakdowns;
        var gross = Calculator.UseNetToGross().ForYear(2026).Calculate(50_000m).Value.MonthlyBreakdowns[0].CalculatedGrossSalary;
        var paidByBudget = Calculator.UseTotalToGross().ForYear(2026).Calculate(100_000m).Value.MonthlyBreakdowns[0].CalculatedGrossSalary;
        string[] expected =
        [
            Row("SGK premium and unemployment insurance", month => month.EmployeeSgkDeduction + month.EmployeeUnemploymentInsuranceDeduction),
            Row("Income tax before the exemption", month => month.EmployeeIncomeTax),
            Row("Exempt income tax", month => month.EmployeeIncomeTaxExemptionAmount),
            Row("Stamp tax after the exemption", month => month.StampTax - month.EmployeeStampTaxExemption),
            Row("Net wage", month => month.NetSalary),
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"A net of 50,000 TRY needs {gross:N2} TRY gross"),
            string.Create(System.Globalization.CultureInfo.InvariantCulture, $"100,000 TRY pays for {paidByBudget:N2} TRY gross"),
        ];

        var readme = new StringBuilder(await ReadAsync("README.md")).Replace("**", string.Empty).ToString();

        await Assert.That(expected.Where(text => !readme.Contains(text, StringComparison.Ordinal))).IsEmpty();

        string Row(string name, Func<MonthlyBreakdown, decimal> amount)
            => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"| {name} | {amount(months[0]):N2} | {amount(months[11]):N2} |");
    }

    [Test]
    public async Task First_calculation()
    {
        // README
        var calculator = SalaryCalculatorBuilder.Create();
        var result = calculator.UseGrossToNet().ForYear(2026).Calculate(60_000m);

        var january = result.Value[MonthsOfYear.January];
        var december = result.Value[MonthsOfYear.December];

        var culture = System.Globalization.CultureInfo.InvariantCulture;
        Console.WriteLine($"January net: {january.FinalNetSalary.ToString("N2", culture)} TRY");
        Console.WriteLine($"December net: {december.FinalNetSalary.ToString("N2", culture)} TRY");
        // end

        await Assert.That(january.EmployeeSgkDeduction + january.EmployeeUnemploymentInsuranceDeduction).IsEqualTo(9_000.00m).Within(0.005m);
        await Assert.That(january.EmployeeIncomeTax).IsEqualTo(7_650.00m).Within(0.005m);
        await Assert.That(january.EmployeeIncomeTaxExemptionAmount).IsEqualTo(4_211.33m).Within(0.005m);
        await Assert.That(january.StampTax - january.EmployeeStampTaxExemption).IsEqualTo(204.70m).Within(0.005m);
        await Assert.That(january.NetSalary).IsEqualTo(47_356.62m).Within(0.005m);
        await Assert.That(december.EmployeeIncomeTax).IsEqualTo(13_770.00m).Within(0.005m);
        await Assert.That(december.EmployeeIncomeTaxExemptionAmount).IsEqualTo(5_615.10m).Within(0.005m);
        await Assert.That(december.NetSalary).IsEqualTo(42_640.40m).Within(0.005m);
    }

    [Test]
    public async Task The_other_two_directions()
    {
        var calculator = Calculator;

        // README
        var netToGross = calculator.UseNetToGross().ForYear(2026).Calculate(50_000m);
        var costToGross = calculator.UseTotalToGross().ForYear(2026).Calculate(100_000m);
        // end

        await Assert.That(netToGross.Value.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(63_697.50m).Within(0.005m);
        await Assert.That(costToGross.Value.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(80_808.08m).Within(0.005m);
    }

    [Test]
    public async Task Month_plan()
    {
        var calculator = Calculator;

        // README
        var plan = MonthPlan.All(60_000m)
            .From(MonthsOfYear.July, 75_000m)
            .Only(MonthsOfYear.March, workedDays: 20);

        var planned = calculator.UseGrossToNet().ForYear(2026).Calculate(plan);
        // end

        await Assert.That(planned.Value.MonthlyBreakdowns[2].CalculatedGrossSalary).IsEqualTo(40_000m).Within(0.005m);
        await Assert.That(planned.Value.MonthlyBreakdowns[11].CalculatedGrossSalary).IsEqualTo(75_000m).Within(0.005m);
    }

    [Test]
    public async Task Months_that_differ()
    {
        var calculator = Calculator;

        // README
        var raise = MonthlyInput.FillForward(
            (MonthsOfYear.January, 60_000m),
            (MonthsOfYear.July, 75_000m));

        var hiredInMarch = MonthlyInput.FillForward(
            (MonthsOfYear.January, 0m),
            (MonthsOfYear.March, 60_000m));

        var withRaise = calculator.UseGrossToNet().ForYear(2026).Calculate(raise);
        var newHire = calculator.UseGrossToNet().ForYear(2026).Calculate(hiredInMarch);
        // end

        await Assert.That(withRaise.Value.CalculatedGrossSalary).IsEqualTo(810_000m).Within(0.005m);
        await Assert.That(newHire.Value.CalculatedGrossSalary).IsEqualTo(600_000m).Within(0.005m);
    }

    [Test]
    public async Task Own_months()
    {
        var calculator = Calculator;

        // README
        var months = MonthsOfYear.AllMonths
            .Select(month => new MonthlyInput(month, 60_000m, workedDays: month == MonthsOfYear.March ? 20 : 30))
            .ToList();

        var withAbsence = calculator.UseGrossToNet().ForYear(2026).Calculate(months);
        // end

        await Assert.That(withAbsence.Value.MonthlyBreakdowns[2].CalculatedGrossSalary).IsEqualTo(40_000m).Within(0.005m);
    }

    [Test]
    public async Task The_situation_of_the_employee()
    {
        var calculator = Calculator;

        // README
        var researcher = calculator.UseGrossToNet()
            .ForYear(2026)
            .WithEmployeeType(EmployeeTypeId.RnD5746)
            .WithEducation(EducationTypeId.Doctorate)
            .WithEmployerDiscount(EmployerSector.Other)
            .Calculate(MonthlyInput.Uniform(150_000m, workedDays: 30, rndDays: 25));

        var pensioner = calculator.UseGrossToNet().ForYear(2026).AsPensioner().Calculate(60_000m);
        var disabled = calculator.UseGrossToNet().ForYear(2026).WithDisability(DisabilityDegreeId.Second).Calculate(60_000m);

        var family2021 = calculator.UseGrossToNet()
            .ForYear(2021)
            .WithAgi(AgiSettings.MarriedSpouseNotWorking(2))
            .Calculate(10_000m);
        // end

        await Assert.That(researcher.Value.MonthlyBreakdowns[0].EmployerIncomeTaxExemptionAmount).IsGreaterThan(0m);
        await Assert.That(pensioner.Value.MonthlyBreakdowns[0].EmployeeUnemploymentInsuranceDeduction).IsEqualTo(0m);
        await Assert.That(disabled.Value.NetSalary).IsGreaterThan(calculator.UseGrossToNet().ForYear(2026).Calculate(60_000m).Value.NetSalary);
        await Assert.That(family2021.Value.MonthlyBreakdowns[0].AgiAmount).IsGreaterThan(0m);
        await Assert.That(researcher.HasWarnings || pensioner.HasWarnings || disabled.HasWarnings || family2021.HasWarnings).IsFalse();
    }

    [Test]
    public async Task Errors()
    {
        var calculator = Calculator;

        // README
        var wrong = calculator.UseGrossToNet().ForYear(1999).Calculate(-1m);

        var messages = wrong.IsFailure
            ? wrong.Errors.Select(error => $"{error.Code}: {error.Message}").ToList()
            : [];
        // end

        await Assert.That(messages.Count).IsGreaterThan(1);
    }

    [Test]
    public async Task Warnings()
    {
        var calculator = Calculator;

        // README
        var ignored = calculator.UseGrossToNet().ForYear(2026).WithAgi(AgiSettings.Unmarried()).Calculate(60_000m);

        var succeeded = ignored.IsSuccess;
        var warnings = ignored.Warnings.ToList();
        // end

        await Assert.That(succeeded).IsTrue();
        await Assert.That(warnings.Select(warning => warning.Code)).IsEquivalentTo([ErrorCode.AgiNotApplicable], CollectionOrdering.Matching);
    }

    [Test]
    public async Task The_request_record()
    {
        var calculator = Calculator;

        // README
        var request = new SalaryCalculationRequest(
            CalculationMode.NetToGross,
            Year: 2026,
            Months: MonthlyInput.Uniform(50_000m),
            EmployerDiscount: EmployerSector.Manufacturing);

        var fromRequest = calculator.Calculate(request);
        // end

        await Assert.That(fromRequest.Value.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(63_697.50m).Within(0.005m);
    }

    [Test]
    public async Task Dependency_injection()
    {
        var services = new ServiceCollection();

        // README
        services.AddSalaryCalculator();
        // end

        await Assert.That(services.Select(service => service.ServiceType)).Contains(typeof(ISalaryCalculator));
    }

    [Test]
    public async Task Metadata()
    {
        // README
        var metadata = SalaryCalculatorMetadataBuilder.Create();

        var years = metadata.GetAvailableYears();
        var hasRnDDays = metadata.IsCapabilityAvailable(Capability.RnDDaysInput, 2026, EmployeeTypeId.Teknokent4691);
        // end

        await Assert.That(years).Contains(2026);
        await Assert.That(hasRnDDays).IsTrue();
    }

    [Test]
    public async Task Own_rates()
    {
        var services = new ServiceCollection();
        var yearsPath = FileSystem.Path.Combine(AppContext.BaseDirectory, "Documentation", "year-constants.json");

        // README
        var parameters = SalaryParameters.Embedded.WithYearsFromFile(yearsPath);
        var custom = SalaryCalculatorBuilder.Create(parameters);
        services.AddSalaryCalculator(parameters);
        // end

        await Assert.That(custom.Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2026, MonthlyInput.Uniform(60_000m))).IsSuccess).IsTrue();
        await using var provider = services.BuildServiceProvider();
        await Assert.That(provider.GetRequiredService<ISalaryCalculator>().Parameters).IsSameReferenceAs(parameters);
    }

    /// <summary>The lines without indentation and empty lines, which are different in a document and in a class.</summary>
    private static async Task<string> ReadAsync(string fileName)
    {
        var lines = await TextFile.ReadLinesAsync(FileSystem.Path.Combine(AppContext.BaseDirectory, "Documentation", fileName));

        return string.Join('\n', lines.Select(line => line.Trim()).Where(line => line.Length > 0));
    }

    private static string WithoutUsings(string code)
        => string.Join('\n', code.Split('\n').Where(line => line.Length > 0 && !line.StartsWith("using ", StringComparison.Ordinal)));

    /// <summary>The two block patterns search the rest of the text again for every opening line without an end, so they keep a time limit.</summary>
    private const int BlockTimeoutInMilliseconds = 10_000;

    private const string ReadmeBlockPattern = "^```(csharp|cs|c#)\n(?<code>.*?)\n```$";
    private const string SourceBlockPattern = "^// README\n(?<code>.*?)\n// end$";
    private const string UsingLinePattern = "^using (?<name>[A-Za-z.]+);$";
    private const RegexOptions BlockOptions = RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.ExplicitCapture;
    private const RegexOptions LineOptions = RegexOptions.Multiline | RegexOptions.ExplicitCapture;

#if NET
    [GeneratedRegex(ReadmeBlockPattern, BlockOptions, BlockTimeoutInMilliseconds)]
    private static partial Regex ReadmeBlock();

    [GeneratedRegex(SourceBlockPattern, BlockOptions, BlockTimeoutInMilliseconds)]
    private static partial Regex SourceBlock();

    [GeneratedRegex(UsingLinePattern, LineOptions, matchTimeoutMilliseconds: Timeout.Infinite)]
    private static partial Regex UsingLine();
#else // GeneratedRegexAttribute and its generator are missing.
    private static Regex ReadmeBlock() => new(ReadmeBlockPattern, BlockOptions, TimeSpan.FromMilliseconds(BlockTimeoutInMilliseconds));

    private static Regex SourceBlock() => new(SourceBlockPattern, BlockOptions, TimeSpan.FromMilliseconds(BlockTimeoutInMilliseconds));

    private static Regex UsingLine() => new(UsingLinePattern, LineOptions, Regex.InfiniteMatchTimeout);
#endif
}
