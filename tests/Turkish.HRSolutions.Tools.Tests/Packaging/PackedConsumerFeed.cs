using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using Testably.Abstractions;
using TUnit.Core.Interfaces;
using Turkish.HRSolutions.Tools.Infrastructure;
using Turkish.HRSolutions.Tools.Tests.Support;

namespace Turkish.HRSolutions.Tools.Tests.Packaging;

/// <summary>
/// The library's package, packed once per test session from the Release build the gate has
/// already run, into a feed of its own; and a throwaway program built against it and run, the
/// way a consumer meets the published package. Everything lives under one temporary root, which
/// stops MSBuild's upward search for build files and carries the repository's SDK pin, so a
/// consumer sees only what it is given. A consumer restores offline: its NuGet.Config clears every
/// inherited source and names only the feed and the machine's global packages folder, into a
/// packages folder of its own, so the packed version never reaches the global folder and a package
/// the build-time restore did not fetch fails the restore by name instead of reaching the network.
/// </summary>
public sealed class PackedConsumerFeed : IAsyncInitializer, IAsyncDisposable
{
    public const string PackageId = "Turkish.HRSolutions.SalaryCalculator";

    /// <summary>The prerelease suffix the packed version carries, so no consumer can resolve a published one.</summary>
    private const string VersionSuffix = "packed-consumer";

    private const string PackedProject = "src/" + PackageId + "/" + PackageId + ".csproj";

    private static readonly RealFileSystem FileSystem = new();

    private readonly CliWrapProcessRunner _runner = new();
    private string? _root;

    /// <summary>Gets the path of the packed package.</summary>
    public string PackagePath { get; private set; } = string.Empty;

    private string Version => FileSystem.Path.GetFileNameWithoutExtension(PackagePath)[(PackageId.Length + 1)..];

    private string Root => _root ?? throw new InvalidOperationException("The feed is not initialized.");

    /// <inheritdoc />
    public async Task InitializeAsync()
    {
        var repository = new RepositoryRoot(FileSystem).Locate();
        _root = FileSystem.Path.Combine(FileSystem.Path.GetTempPath(), "salary-calculator-packed-consumer-" + Guid.NewGuid().ToString("N"));
        var feed = FileSystem.Path.Combine(_root, "feed");
        _ = FileSystem.Directory.CreateDirectory(feed);

        // The root's own build files end MSBuild's upward search here, and its global.json is the
        // repository's, so every consumer builds on the SDK the repository pins.
        await FileSystem.File.WriteAllTextAsync(FileSystem.Path.Combine(_root, "Directory.Build.props"), "<Project />");
        await FileSystem.File.WriteAllTextAsync(FileSystem.Path.Combine(_root, "Directory.Build.targets"), "<Project />");
        FileSystem.File.Copy(FileSystem.Path.Combine(repository, "global.json"), FileSystem.Path.Combine(_root, "global.json"));

        var globalPackages = await GlobalPackagesFolderAsync();
        await FileSystem.File.WriteAllTextAsync(FileSystem.Path.Combine(_root, "NuGet.Config"), NuGetConfig(feed, globalPackages));

        var packed = await RunAsync(
            ["pack", FileSystem.Path.Combine(repository, PackedProject), "--configuration", "Release", "--no-build",
                "--output", feed, "-p:VersionSuffix=" + VersionSuffix, "-p:EnablePackageValidation=false", "-nodeReuse:false"],
            repository,
            CancellationToken.None);
        if (packed.ExitCode != 0)
        {
            throw new InvalidOperationException(
                "Packing " + PackedProject + " failed; the packed-consumer tests need the Release build the gate runs first.\n" + packed.Output);
        }

        PackagePath = FileSystem.Directory.EnumerateFiles(feed, "*.nupkg").Single();
    }

    /// <summary>Reads a text file of the package.</summary>
    /// <param name="name">Its path in the package.</param>
    /// <returns>The text.</returns>
    public async Task<string> ReadPackedAsync(string name)
    {
        await using var stream = FileSystem.File.OpenRead(PackagePath);
        await using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        var entry = archive.GetEntry(name) ?? throw new InvalidOperationException("The package carries no " + name + ".");
        using var reader = new StreamReader(await entry.OpenAsync());
        return await reader.ReadToEndAsync();
    }

    /// <summary>Restores and builds a console program that references the package and nothing else, and runs it.</summary>
    /// <param name="program">The C# source of the program.</param>
    /// <param name="cancellationToken">The test's token.</param>
    /// <returns>The exit code and the output of the program, or of the build when that failed.</returns>
    public async Task<ConsumerRun> RunConsumerAsync(string program, CancellationToken cancellationToken)
    {
        var directory = FileSystem.Path.Combine(Root, "consumer");
        _ = FileSystem.Directory.CreateDirectory(directory);
        var project = FileSystem.Path.Combine(directory, "Consumer.csproj");
        await FileSystem.File.WriteAllTextAsync(project, ConsumerProject(await DefaultTargetFrameworkAsync(cancellationToken)), cancellationToken);
        await FileSystem.File.WriteAllTextAsync(FileSystem.Path.Combine(directory, "Program.cs"), program, cancellationToken);

        // No compiler server: it would outlive the test and could hold a file of the folder that is deleted afterwards.
        var output = FileSystem.Path.Combine(directory, "out");
        var built = await RunAsync(
            ["build", project, "-nologo", "-nodeReuse:false", "-tl:off", "-v:q", "-clp:NoSummary", "--output", output,
                "-p:UseSharedCompilation=false", "-p:RestoreConfigFile=" + FileSystem.Path.Combine(Root, "NuGet.Config")],
            directory,
            cancellationToken);

        return built.ExitCode == 0
            ? await RunAsync([FileSystem.Path.Combine(output, "Consumer.dll")], directory, cancellationToken)
            : built;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        if (_root is not null)
        {
            FileSystem.Directory.Delete(_root, recursive: true);
        }

        return ValueTask.CompletedTask;
    }

    private static string NuGetConfig(string feed, string globalPackages) =>
        $"""
        <?xml version="1.0" encoding="utf-8"?>
        <configuration>
          <packageSources>
            <clear />
            <add key="packed" value="{feed}" />
            <add key="global-packages" value="{globalPackages}" />
          </packageSources>
        </configuration>
        """;

    private string ConsumerProject(string targetFramework) =>
        $"""
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <OutputType>Exe</OutputType>
            <TargetFramework>{targetFramework}</TargetFramework>
            <UseAppHost>false</UseAppHost>
            <DisableTransitiveFrameworkReferenceDownloads>true</DisableTransitiveFrameworkReferenceDownloads>
            <RestorePackagesPath>{FileSystem.Path.Combine(Root, "packages")}</RestorePackagesPath>
          </PropertyGroup>
          <ItemGroup>
            <PackageReference Include="{PackageId}" Version="{Version}" />
          </ItemGroup>
        </Project>
        """;

    private static async Task<string> DefaultTargetFrameworkAsync(CancellationToken cancellationToken)
    {
        var path = FileSystem.Path.Combine(new RepositoryRoot(FileSystem).Locate(), "Directory.Build.props");
        var document = XDocument.Parse(await FileSystem.File.ReadAllTextAsync(path, cancellationToken));
        return (string?)document.Root?.Elements("PropertyGroup").Elements("DefaultTargetFramework").SingleOrDefault()
            ?? throw new InvalidOperationException("The repository's Directory.Build.props names no DefaultTargetFramework.");
    }

    private async Task<string> GlobalPackagesFolderAsync()
    {
        var listed = await RunAsync(["nuget", "locals", "global-packages", "--list"], Root, CancellationToken.None);
        const string prefix = "global-packages:";
        var line = listed.Output.Split('\n').Select(static text => text.Trim()).FirstOrDefault(text => text.StartsWith(prefix, StringComparison.Ordinal));
        return line is null
            ? throw new InvalidOperationException("The global packages folder could not be read:\n" + listed.Output)
            : line[prefix.Length..].Trim();
    }

    private async Task<ConsumerRun> RunAsync(IReadOnlyList<string> arguments, string workingDirectory, CancellationToken cancellationToken)
    {
        var result = await _runner.RunAsync("dotnet", arguments, workingDirectory, cancellationToken);
        return new ConsumerRun(result.ExitCode, Encoding.UTF8.GetString(result.StandardOutput) + result.StandardError);
    }
}
