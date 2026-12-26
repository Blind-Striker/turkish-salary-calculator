using System.IO.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Extensions.DependencyInjection;
using Spectre.Console.Cli.Testing;
using Testably.Abstractions;
using Testably.Abstractions.Testing;
using Turkish.HRSolutions.Tools.Benchmarks;
using Turkish.HRSolutions.Tools.Clones;
using Turkish.HRSolutions.Tools.Commands;
using Turkish.HRSolutions.Tools.Infrastructure;
using Turkish.HRSolutions.Tools.Infrastructure.Logging;
using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests;

public sealed class ToolAppTests
{
    [Test]
    public async Task RunAsync_Should_Render_A_Clone_Refusal_Without_Propagation()
    {
        var scenario = await new CloneScenario().WithoutDetector().BuildAsync();
        var result = await RunWithoutPropagationAsync(scenario);

        await Assert.That(result.ExitCode).IsEqualTo(1);
        await Assert.That(result.Output).StartsWith("Refused: ");
        await Assert.That(result.Output).Contains("The clone detector is not installed.");
    }

    [Test]
    [Arguments("benchmark", 1, "Refused: bad [benchmark]\nsecond line\n")]
    [Arguments("clone", 1, "Refused: bad [clone]\n")]
    [Arguments("bug", -1, "Error: bad [bug]\n")]
    [Arguments("timeout", -1, "Error: bad [timeout]\n")]
    [Arguments("cancel", 130, "")]
    [Arguments("cancelled-refusal", 130, "")]
    public async Task RunAsync_Should_Map_Failures_Without_Propagation(string kind, int exitCode, string output)
    {
        using var cancellation = new CancellationTokenSource();
        var message = $"bad [{kind}]";
        Exception exception = kind switch
        {
            "benchmark" => new BenchmarkRunException(message + "\nsecond line"),
            "clone" => new CloneDetectorException(message),
            "cancel" => new OperationCanceledException(),
            "timeout" => new OperationCanceledException(message),
            "cancelled-refusal" => new CloneDetectorException(message),
            _ => new InvalidOperationException(message, new IOException("hidden cause")),
        };
        var scenario = await new CloneScenario().WithBrokenRun("src", async () =>
        {
            if (kind is "cancel" or "cancelled-refusal")
            {
                await cancellation.CancelAsync();
            }
            throw exception;
        }).BuildAsync();
        var result = await RunWithoutPropagationAsync(scenario, cancellationToken: cancellation.Token);

        await Assert.That(result.ExitCode).IsEqualTo(exitCode);
        await Assert.That(result.Output.Replace("\r\n", "\n", StringComparison.Ordinal)).IsEqualTo(output);
    }

    [Test]
    public async Task RunAsync_Should_Return_Cancellation_When_A_Refusal_Follows_Cancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var scenario = await new CloneScenario().WithBrokenRun("src", async () =>
        {
            await cancellation.CancelAsync();
            throw new CloneDetectorException("detector interrupted");
        }).BuildAsync();

        var exitCode = await ToolApp.RunAsync(["verify-clones"], cancellation.Token, scenario.Replace);

        await Assert.That(exitCode).IsEqualTo(130);
    }

    [Test]
    public async Task RunAsync_Should_Preserve_Parse_Error_Output_Without_A_Resolver()
    {
        using var registrar = ToolApp.CreateRegistrar();
        var tester = new CommandAppTester(registrar);
        tester.Configure(ToolApp.Configure);
        var baseline = new CommandAppTester();
        baseline.Configure(configurator => configurator.SetApplicationName("salary-tool"));

        var result = await tester.RunAsync(["--unknown"]);
        var expected = await baseline.RunAsync(["--unknown"]);

        await Assert.That(result.ExitCode).IsEqualTo(-1);
        await Assert.That(result.Output).IsEqualTo(expected.Output);
    }

    [Test]
    public async Task CreateServices_Should_Resolve_Full_Hosting_Composition()
    {
        await using var provider = ToolApp.CreateServices().BuildServiceProvider();

        var fileSystem = provider.GetRequiredService<IFileSystem>();
        var console = provider.GetRequiredService<IAnsiConsole>();
        var logger = provider.GetRequiredService<ILogger<VerifyClonesCommand>>();
        var loggingOptions = provider.GetRequiredService<ToolLoggingOptions>();
        var detector = provider.GetRequiredService<CloneDetector>();
        var processRunner = provider.GetRequiredService<IProcessRunner>();
        var interceptors = provider.GetServices<ICommandInterceptor>().ToArray();

        await Assert.That(fileSystem).IsTypeOf<RealFileSystem>();
        await Assert.That(console).IsSameReferenceAs(AnsiConsole.Console);
        await Assert.That(logger).IsNotNull();
        await Assert.That(loggingOptions).IsNotNull();
        await Assert.That(detector).IsNotNull();
        await Assert.That(processRunner).IsTypeOf<CliWrapProcessRunner>();
        await Assert.That(interceptors.Length).IsEqualTo(1);
        await Assert.That(interceptors[0]).IsTypeOf<GlobalOptionsInterceptor>();
    }

    [Test]
    public async Task CreateRegistrar_Should_Apply_Seam_Overrides_After_Production_Registrations()
    {
        var expected = new MockFileSystem();
        using var registrar = ToolApp.CreateRegistrar(services => services.AddSingleton<IFileSystem>(expected));
        var resolver = registrar.Build();

        var actual = resolver.Resolve(typeof(IFileSystem));

        await Assert.That(actual).IsSameReferenceAs(expected);
    }

    [Test]
    public async Task RunAsync_Should_Apply_Global_Logging_Options_Before_Command_Execution()
    {
        const string logPath = "logs/tool.log";
        var scenario = await new CloneScenario().WithPassingRuns().BuildAsync();
        var fileSystem = scenario.FileSystem;
        var result = await RunWithoutPropagationAsync(scenario, ["verify-clones", "--log-level", "debug", "--log-file", logPath]);

        await Assert.That(result.ExitCode).IsEqualTo(0);
        await Assert.That(fileSystem.Directory.EnumerateFiles(fileSystem.Path.GetFullPath("logs")))
            .Contains(fileSystem.Path.GetFullPath(logPath));
        var log = await fileSystem.File.ReadAllTextAsync(logPath, CancellationToken.None);
        await Assert.That(log).Contains("Verify-clones invoked at");
    }

    [Test]
    public async Task RunAsync_Should_Return_Nonzero_When_Command_Is_Unknown()
    {
        using var registrar = ToolApp.CreateRegistrar();
        var tester = new CommandAppTester(registrar);
        tester.Configure(ToolApp.Configure);

        var result = await tester.RunAsync(["does-not-exist"]);

        await Assert.That(result.ExitCode).IsNotEqualTo(0);
    }

    private static async Task<CommandAppResult> RunWithoutPropagationAsync(CloneScenario scenario,
        string[]? arguments = null, CancellationToken cancellationToken = default)
    {
        using var registrar = ToolApp.CreateRegistrar(scenario.Replace);
        var tester = new CommandAppTester(registrar, new CommandAppTesterSettings { TrimConsoleOutput = false });
        tester.Configure(configurator => ToolApp.Configure(configurator, cancellationToken));
        return await tester.RunAsync(arguments ?? ["verify-clones"], cancellationToken);
    }
}
