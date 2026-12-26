using System.IO.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console.Cli.Testing;
using Spectre.Console.Testing;
using Testably.Abstractions.Testing;

namespace Turkish.HRSolutions.Tools.Tests.Commands;

public sealed class CompareBenchmarksCommandTests
{
    /// <summary>Without a shared case the table would show only new and gone rows, which reads like a comparison.</summary>
    [Test]
    public async Task Execute_Should_Fail_Naming_Both_Runtime_Label_Sets_When_The_Runs_Share_No_Case()
    {
        var result = await CompareAsync(Report(".NET 10.0", "0.16.0", "Linux"), Report(".NET 11.0", "0.16.0", "Linux"));

        await Assert.That(result.ExitCode).IsEqualTo(1);
        await Assert.That(result.Output).StartsWith(
            "Refused: The runs share no benchmark case. Runtimes before: '.NET 10.0'. Runtimes after: '.NET 11.0'.");
    }

    /// <summary>Numbers of two machines or two BenchmarkDotNet versions are not comparable, and only the identity shows it.</summary>
    [Test]
    public async Task Execute_Should_Print_The_BenchmarkDotNet_Version_And_The_Host_Of_Each_Run()
    {
        var result = await CompareAsync(Report(".NET 11.0", "0.15.8", "Windows [10.0]"), Report(".NET 11.0", "0.16.0", "Linux"));

        await Assert.That(result.ExitCode).IsEqualTo(0);
        await Assert.That(result.Output).IsEqualTo(
            "before BenchmarkDotNet: 0.15.8\n"
            + "before host: Windows [10.0]; AMD EPYC-Rome Processor with more characters than a redirected line has; SDK unknown\n"
            + "after BenchmarkDotNet: 0.16.0\n"
            + "after host: Linux; AMD EPYC-Rome Processor with more characters than a redirected line has; SDK unknown");
    }

    /// <summary>The .NET 10 cases still join, so the comparison succeeds, but the missing .NET 11 leg must be named.</summary>
    [Test]
    public async Task Execute_Should_Warn_When_The_Runs_Carry_Different_Runtime_Legs()
    {
        var both = Report(".NET 10.0", "0.16.0", "Linux").Replace(
            "\"Benchmarks\": [ {",
            "\"Benchmarks\": [ { \"DisplayInfo\": \"YearBenchmarks.Standard: Job-ABC(Runtime=.NET 11.0)\", \"Type\": \"YearBenchmarks\", \"Method\": \"Standard\", \"Parameters\": \"\", "
            + "\"Statistics\": { \"Median\": 1 }, \"Memory\": { \"BytesAllocatedPerOperation\": 1 } }, {",
            StringComparison.Ordinal);

        var result = await CompareAsync(both, Report(".NET 10.0", "0.16.0", "Linux"));

        await Assert.That(result.ExitCode).IsEqualTo(0);
        await Assert.That(result.Output).Contains(
            "warning: the runs carry different runtime legs (before: '.NET 10.0', '.NET 11.0'; after: '.NET 10.0')");
    }

    private static string Report(string runtime, string version, string operatingSystem) =>
        $$"""
          {
            "HostEnvironmentInfo": {
              "BenchmarkDotNetVersion": "{{version}}", "OsVersion": "{{operatingSystem}}",
              "ProcessorName": "AMD EPYC-Rome Processor with more characters than a redirected line has"
            },
            "Benchmarks": [ {
              "DisplayInfo": "YearBenchmarks.Standard: Job-ABC(Runtime={{runtime}}, IterationCount=3)",
              "Type": "YearBenchmarks", "Method": "Standard", "Parameters": "",
              "Statistics": { "Median": 28520.5 }, "Memory": { "BytesAllocatedPerOperation": 5760 }
            } ]
          }
          """;

    private static async Task<CommandAppResult> CompareAsync(string before, string after)
    {
        var files = new MockFileSystem();
        files.Directory.CreateDirectory(files.Path.Combine("before", "results"));
        files.Directory.CreateDirectory(files.Path.Combine("after", "results"));
        await files.File.WriteAllTextAsync(files.Path.Combine("before", "results", "Year-report-full.json"), before);
        await files.File.WriteAllTextAsync(files.Path.Combine("after", "results", "Year-report-full.json"), after);

        using var registrar = ToolApp.CreateRegistrar(services => services.AddSingleton<IFileSystem>(files));
        using var console = new TestConsole();
        _ = console.Width(80);
        var tester = new CommandAppTester(registrar, new CommandAppTesterSettings(), console);
        tester.Configure(ToolApp.Configure);

        return await tester.RunAsync(["compare-benchmarks", "before", "after"]);
    }
}
