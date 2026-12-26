using System.IO.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Extensions.DependencyInjection;
using Testably.Abstractions;
using Turkish.HRSolutions.Tools.Benchmarks;
using Turkish.HRSolutions.Tools.Clones;
using Turkish.HRSolutions.Tools.Commands;
using Turkish.HRSolutions.Tools.Infrastructure;
using Turkish.HRSolutions.Tools.Infrastructure.Logging;

namespace Turkish.HRSolutions.Tools;

/// <summary>Composition root for the repo tool: DI registrar plus the command surface.</summary>
public static class ToolApp
{
    /// <summary>Builds the tool's complete production service collection.</summary>
    internal static ServiceCollection CreateServices(Action<IServiceCollection>? overrideServices = null)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IFileSystem, RealFileSystem>();
        services.AddSingleton(AnsiConsole.Console);
        services.AddSingleton<ToolLoggingOptions>();
        services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace));
        services.AddSingleton<ILoggerProvider, SpectreConsoleLoggerProvider>();
        services.AddSingleton<ILoggerProvider, FileLoggerProvider>();
        services.AddSingleton<IProcessRunner, CliWrapProcessRunner>();
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<BenchmarkRun>();
        services.AddSingleton<CloneDetector>();
        services.AddSingleton<ICommandInterceptor, GlobalOptionsInterceptor>();

        overrideServices?.Invoke(services);
        return services;
    }

    /// <summary>Builds the DI registrar; tests inject service overrides.</summary>
    internal static DependencyInjectionRegistrar CreateRegistrar(Action<IServiceCollection>? overrideServices = null)
    {
        return new DependencyInjectionRegistrar(CreateServices(overrideServices));
    }

    /// <summary>Registers the command surface; shared by the app and <c>CommandAppTester</c>.</summary>
    internal static void Configure(IConfigurator configurator) => Configure(configurator, CancellationToken.None);

    internal static void Configure(IConfigurator configurator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(configurator);

        configurator.SetApplicationName("salary-tool");
        configurator.SetExceptionHandler((exception, _) =>
            new ToolExceptionHandler(configurator.Settings.Console ?? AnsiConsole.Console)
                .Handle(exception, configurator.Settings.CancellationExitCode, cancellationToken));
        configurator
            .AddCommand<CompareBenchmarksCommand>("compare-benchmarks")
            .WithDescription("Compare two BenchmarkDotNet run folders by exact allocated bytes and median time.");
        configurator
            .AddCommand<CheckAllocationsCommand>("check-allocations")
            .WithDescription("Fail when a benchmark run allocates more, or clearly less, than the recorded baseline.");
        configurator
            .AddCommand<VerifyClonesCommand>("verify-clones")
            .WithDescription("Run the pinned clone detector: src/, tools/, tests/, playground/ and sandbox/ against their baselines.");
    }

    /// <summary>Runs the tool and cancels it when an interrupt signal arrives.</summary>
    public static async Task<int> RunUntilInterruptedAsync(string[] args)
    {
        ArgumentNullException.ThrowIfNull(args);

        using var interrupts = new ToolInterrupts();
        return await interrupts.RunAsync(token => RunAsync(args, token)).ConfigureAwait(false);
    }

    /// <summary>Runs the tool with the caller's cancellation token.</summary>
    public static Task<int> RunAsync(string[] args, CancellationToken cancellationToken = default) =>
        RunAsync(args, cancellationToken, null);

    internal static async Task<int> RunAsync(string[] args, CancellationToken cancellationToken,
        Action<IServiceCollection>? overrideServices = null)
    {
        ArgumentNullException.ThrowIfNull(args);

        using var registrar = CreateRegistrar(overrideServices);
        var app = new CommandApp(registrar);
        app.Configure(configurator => Configure(configurator, cancellationToken));
        return await app.RunAsync(args, cancellationToken).ConfigureAwait(false);
    }
}
