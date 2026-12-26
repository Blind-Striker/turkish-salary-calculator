using System.Globalization;
using System.IO.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;
using Spectre.Console.Cli;
using Spectre.Console.Cli.Extensions.DependencyInjection;
using Turkish.HRSolutions.Tools.Benchmarks;
using Turkish.HRSolutions.Tools.Clones;
using Turkish.HRSolutions.Tools.Commands;

namespace Turkish.HRSolutions.Tools;

/// <summary>
/// The composition root of the repository tool: its services and its commands.
/// </summary>
public static class ToolApp
{
    private const int LogWidth = 4096;

    /// <summary>Runs one command.</summary>
    public static async Task<int> RunAsync(string[] args)
    {
        if (Console.IsOutputRedirected)
        {
            // Spectre wraps redirected output at 80 columns, which cuts paths in logs.
            AnsiConsole.Profile.Width = LogWidth;
        }

        using var registrar = new DependencyInjectionRegistrar(CreateServices());
        var app = new CommandApp(registrar);
        app.Configure(Configure);

        return await app.RunAsync(args).ConfigureAwait(false);
    }

    private static ServiceCollection CreateServices()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IFileSystem, FileSystem>();
        services.AddSingleton(AnsiConsole.Console);
        services.AddSingleton<CloneDetector>();
        services.AddSingleton<BenchmarkRun>();

        return services;
    }

    private static void Configure(IConfigurator configurator)
    {
        configurator.SetApplicationName("salary-tool");
        configurator.SetExceptionHandler((exception, _) =>
        {
            var label = exception is ToolRefusalException ? "Refused" : "Error";
            AnsiConsole.MarkupLineInterpolated(CultureInfo.InvariantCulture, $"[red]{label}:[/] {exception.Message}");

            return 1;
        });
        configurator
            .AddCommand<VerifyClonesCommand>("verify-clones")
            .WithDescription("Find copied C# code that the committed baselines do not hold.");
        configurator
            .AddCommand<CheckAllocationsCommand>("check-allocations")
            .WithDescription("Compare the bytes of a benchmark run with the recorded ones.");
        configurator
            .AddCommand<CompareBenchmarksCommand>("compare-benchmarks")
            .WithDescription("Print two benchmark runs side by side, for a pull request.");
    }
}
