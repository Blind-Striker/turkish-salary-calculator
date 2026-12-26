using System.IO.Abstractions;
using System.Text.RegularExpressions;
using Microsoft.Extensions.DependencyInjection;
using Turkish.HRSolutions.SalaryCalculator.Application.Extensions;
using Turkish.HRSolutions.SalaryCalculator.Application.Requests;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Application.Validation;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Enums;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.DependencyInjection;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Documentation;

/// <summary>
/// The C# examples of README.md, compiled and run. <see cref="Every_example_of_the_README_Should_Be_Here"/> fails when an
/// example changes in one place only.
/// </summary>
public sealed partial class ReadmeExamplesTests
{
    private static readonly FileSystem FileSystem = new();

    private static readonly ISalaryCalculator Calculator = SalaryCalculatorBuilder.Create();

    [Test]
    public async Task Every_example_of_the_README_Should_Be_Here()
    {
        var readme = await ReadLinesAsync("README.md");
        var source = await ReadLinesAsync("ReadmeExamplesTests.cs");

        var examples = Example().Matches(readme).Select(match => match.Groups["code"].Value).ToList();
        var missing = examples.Where(example => !source.Contains(example, StringComparison.Ordinal));

        await Assert.That(examples).IsNotEmpty();
        await Assert.That(missing).IsEmpty();
    }

    [Test]
    public async Task First_calculation()
    {
        var calculator = SalaryCalculatorBuilder.Create();
        var result = calculator.UseGrossToNet.ForYear(2026).Calculate(60_000m);

        var january = result.Value.MonthlyBreakdowns[0];
        var december = result.Value.MonthlyBreakdowns[11];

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

        var netToGross = calculator.UseNetToGross.ForYear(2026).Calculate(50_000m);
        var costToGross = calculator.UseTotalToGross.ForYear(2026).Calculate(100_000m);

        await Assert.That(netToGross.Value.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(63_697.50m).Within(0.005m);
        await Assert.That(costToGross.Value.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(80_808.08m).Within(0.005m);
    }

    [Test]
    public async Task Months_that_differ()
    {
        var calculator = Calculator;

        var raise = MonthlyInput.FillForward(
            (MonthsOfYear.January, 60_000m),
            (MonthsOfYear.July, 75_000m));

        var hiredInMarch = MonthlyInput.FillForward(
            (MonthsOfYear.January, 0m),
            (MonthsOfYear.March, 60_000m));

        var withRaise = calculator.UseGrossToNet.ForYear(2026).Calculate(raise);
        var newHire = calculator.UseGrossToNet.ForYear(2026).Calculate(hiredInMarch);

        await Assert.That(withRaise.Value.CalculatedGrossSalary).IsEqualTo(810_000m).Within(0.005m);
        await Assert.That(newHire.Value.CalculatedGrossSalary).IsEqualTo(600_000m).Within(0.005m);
    }

    [Test]
    public async Task Own_months()
    {
        var calculator = Calculator;

        var months = MonthsOfYear.AllMonths
            .Select(month => new MonthlyInput(month, 60_000m, workedDays: month == MonthsOfYear.March ? 20 : 30))
            .ToList();

        var withAbsence = calculator.UseGrossToNet.ForYear(2026).Calculate(months);

        await Assert.That(withAbsence.Value.MonthlyBreakdowns[2].CalculatedGrossSalary).IsEqualTo(40_000m).Within(0.005m);
    }

    [Test]
    public async Task The_situation_of_the_employee()
    {
        var calculator = Calculator;

        var researcher = calculator.UseGrossToNet
            .ForYear(2026)
            .WithEmployeeType(EmployeeTypeId.RnD5746)
            .WithRnDSettings(rnd => rnd.WithEducation(EducationTypeId.Doctorate))
            .WithEmployerDiscount(EmployerSector.Other)
            .Calculate(MonthlyInput.Uniform(150_000m, workedDays: 30, rndDays: 25));

        var pensioner = calculator.UseGrossToNet.ForYear(2026).AsPensioner().Calculate(60_000m);
        var disabled = calculator.UseGrossToNet.ForYear(2026).WithDisability(DisabilityDegreeId.Second).Calculate(60_000m);

        var family2021 = calculator.UseGrossToNet
            .ForYear(2021)
            .WithAgi(agi => agi.SpouseNotWorking().WithChildren(2))
            .Calculate(10_000m);

        await Assert.That(researcher.Value.MonthlyBreakdowns[0].EmployerIncomeTaxExemptionAmount).IsGreaterThan(0m);
        await Assert.That(pensioner.Value.MonthlyBreakdowns[0].EmployeeUnemploymentInsuranceDeduction).IsEqualTo(0m);
        await Assert.That(disabled.Value.NetSalary).IsGreaterThan(calculator.UseGrossToNet.ForYear(2026).Calculate(60_000m).Value.NetSalary);
        await Assert.That(family2021.Value.MonthlyBreakdowns[0].AgiAmount).IsGreaterThan(0m);
        await Assert.That(researcher.HasWarnings || pensioner.HasWarnings || disabled.HasWarnings || family2021.HasWarnings).IsFalse();
    }

    [Test]
    public async Task Errors()
    {
        var calculator = Calculator;

        var wrong = calculator.UseGrossToNet.ForYear(1999).Calculate(-1m);

        var messages = wrong.IsFailure
            ? wrong.Errors.Select(error => $"{error.Code}: {error.Message}").ToList()
            : [];

        await Assert.That(messages.Count).IsGreaterThan(1);
    }

    [Test]
    public async Task Warnings()
    {
        var calculator = Calculator;

        var ignored = calculator.UseGrossToNet.ForYear(2026).WithAgi(agi => agi.Unmarried()).Calculate(60_000m);

        var succeeded = ignored.IsSuccess;
        var warnings = ignored.Warnings.ToList();

        await Assert.That(succeeded).IsTrue();
        await Assert.That(warnings.Select(warning => warning.Code)).IsEquivalentTo([ErrorCode.AgiNotApplicable]);
    }

    [Test]
    public async Task The_request_record()
    {
        var calculator = Calculator;

        var request = new SalaryCalculationRequest(
            CalculationMode.NetToGross,
            Year: 2026,
            Months: MonthlyInput.Uniform(50_000m),
            EmployerDiscount: EmployerSector.Manufacturing);

        var fromRequest = calculator.Calculate(request);

        await Assert.That(fromRequest.Value.MonthlyBreakdowns[0].CalculatedGrossSalary).IsEqualTo(63_697.50m).Within(0.005m);
    }

    [Test]
    public async Task Dependency_injection()
    {
        var services = new ServiceCollection();

        services.AddSalaryCalculator();

        await Assert.That(services.Any(service => service.ServiceType == typeof(ISalaryCalculator))).IsTrue();
    }

    [Test]
    public async Task Metadata()
    {
        var metadata = SalaryCalculatorMetadataBuilder.Create();

        var years = metadata.GetAvailableYears();
        var hasRnDDays = metadata.IsCapabilityAvailable(Capability.RnDDaysInput, 2026, EmployeeTypeId.Teknokent4691);

        await Assert.That(years).Contains(2026);
        await Assert.That(hasRnDDays).IsTrue();
    }

    [Test]
    public async Task Own_rates()
    {
        var yearsPath = FileSystem.Path.Combine(AppContext.BaseDirectory, "Documentation", "year-constants.json");
        var constantsPath = FileSystem.Path.Combine(AppContext.BaseDirectory, "Documentation", "calculation-constants.json");

        var custom = SalaryCalculatorBuilder.Create(config => config.UseFileSystem(yearsPath, constantsPath));

        await Assert.That(custom.Calculate(new SalaryCalculationRequest(CalculationMode.GrossToNet, 2026, MonthlyInput.Uniform(60_000m))).IsSuccess).IsTrue();
    }

    /// <summary>The lines without indentation, empty lines and usings, which are different in a document and in a class.</summary>
    private static async Task<string> ReadLinesAsync(string fileName)
    {
        var lines = await FileSystem.File.ReadAllLinesAsync(FileSystem.Path.Combine(AppContext.BaseDirectory, "Documentation", fileName));

        return string.Join('\n', lines.Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith("using ", StringComparison.Ordinal)));
    }

    [GeneratedRegex("^```csharp\n(?<code>.*?)\n```$", RegexOptions.Multiline | RegexOptions.Singleline | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1_000)]
    private static partial Regex Example();
}
