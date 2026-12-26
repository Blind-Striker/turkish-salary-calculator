using System.ComponentModel;
using System.Diagnostics;
using System.IO.Abstractions;
using System.Text.Json;
using CliWrap;
using CliWrap.Buffered;
using Testably.Abstractions;
using TUnit.Core.Interfaces;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// Client for calling Angular salary calculator CLI tool.
/// Thread-safe and designed for parallel test execution.
/// </summary>
public sealed class AngularCalculatorClient : IAsyncInitializer, IAsyncDisposable
{
    private readonly IFileSystem _fileSystem;
    private string? _cliDirectory;
    private bool _initialized;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    /// <summary>
    /// Initializes a new instance of the <see cref="AngularCalculatorClient"/> class.
    /// </summary>
    public AngularCalculatorClient()
        : this(new RealFileSystem())
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AngularCalculatorClient"/> class.
    /// </summary>
    /// <param name="fileSystem">The file system abstraction.</param>
    public AngularCalculatorClient(IFileSystem fileSystem)
    {
        _fileSystem = fileSystem;
    }

    /// <summary>
    /// Initializes the client by verifying its prerequisites. A missing one is an error that names the command to run.
    /// </summary>
    public async Task InitializeAsync()
    {
        await _initLock.WaitAsync();
        try
        {
            if (_initialized)
            {
                return;
            }

            var repoRoot = ResolveRepoRoot(_fileSystem);
            _cliDirectory = _fileSystem.Path.Combine(repoRoot, "tests", "tools", "angular-parity-fixtures");

            // A submodule that was never initialized leaves an empty folder, so a file inside it is checked.
            if (!_fileSystem.File.Exists(_fileSystem.Path.Combine(repoRoot, "external", "maas-hesaplama", "package.json")))
            {
                throw new InvalidOperationException(
                    "The Angular project is not checked out at external/maas-hesaplama. Run once: git submodule update --init");
            }

            // Verify CLI tool exists
            var calculateTsPath = _fileSystem.Path.Combine(_cliDirectory, "src", "calculate.ts");
            if (!_fileSystem.File.Exists(calculateTsPath))
            {
                throw new InvalidOperationException(
                    "Angular calculator CLI not found at " + calculateTsPath);
            }

            await RequireBunAsync();

            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <summary>
    /// Calculates salary using Angular's calculator via CLI.
    /// </summary>
    /// <param name="input">Calculation input parameters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Angular CLI response containing calculation output.</returns>
    public async Task<AngularCliResponse> CalculateAsync(TestInput input, CancellationToken cancellationToken = default)
    {
        if (!_initialized)
        {
            throw new InvalidOperationException("Client not initialized. Call InitializeAsync() first.");
        }

        var inputJson = JsonSerializer.Serialize(input, ParityJsonContext.Default.TestInput);

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var result = await Cli.Wrap("bun")
                .WithArguments(["run", "src/calculate.ts"])
                .WithWorkingDirectory(_cliDirectory!)
                .WithStandardInputPipe(PipeSource.FromString(inputJson))
                .WithValidation(CommandResultValidation.None)
                .ExecuteBufferedAsync(cancellationToken);

            stopwatch.Stop();

            if (string.IsNullOrWhiteSpace(result.StandardOutput))
            {
                return new AngularCliResponse
                {
                    Success = false,
                    Error = new AngularCliError
                    {
                        Code = "INTERNAL_ERROR",
                        Message = "No output from CLI",
                        Details = string.IsNullOrWhiteSpace(result.StandardError)
                            ? null
                            : [result.StandardError],
                    },
                    ElapsedMs = stopwatch.ElapsedMilliseconds,
                };
            }

            var response = JsonSerializer.Deserialize(result.StandardOutput, ParityJsonContext.Default.AngularCliResponse);
            if (response is null)
            {
                return new AngularCliResponse
                {
                    Success = false,
                    Error = new AngularCliError
                    {
                        Code = "INTERNAL_ERROR",
                        Message = "Failed to deserialize CLI response",
                        Details = [result.StandardOutput],
                    },
                    ElapsedMs = stopwatch.ElapsedMilliseconds,
                };
            }

            response.ElapsedMs = stopwatch.ElapsedMilliseconds;
            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            return new AngularCliResponse
            {
                Success = false,
                Error = new AngularCliError
                {
                    Code = "INTERNAL_ERROR",
                    Message = ex.Message,
                    Details = ex.StackTrace is not null ? [ex.StackTrace] : null,
                },
                ElapsedMs = stopwatch.ElapsedMilliseconds,
            };
        }
    }

    /// <summary>Without this, every scenario fails on its own with a message about files and permissions.</summary>
    private static async Task RequireBunAsync()
    {
        try
        {
            await Cli.Wrap("bun").WithArguments("--version").ExecuteBufferedAsync();
        }
        catch (Win32Exception exception)
        {
            throw new InvalidOperationException("Bun is not on the PATH. Install it from https://bun.sh and run the live comparison again.", exception);
        }
    }

    internal static string ResolveRepoRoot(IFileSystem fileSystem)
    {
        var current = fileSystem.DirectoryInfo.New(fileSystem.Directory.GetCurrentDirectory());

        while (current is not null)
        {
            var slnPath = fileSystem.Path.Combine(current.FullName, "TurkishHRSolutions.slnx");
            if (fileSystem.File.Exists(slnPath))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new InvalidOperationException(
            "Could not locate repository root (TurkishHRSolutions.slnx).");
    }

    /// <summary>
    /// Disposes resources.
    /// </summary>
    public ValueTask DisposeAsync()
    {
        _initLock.Dispose();
        return ValueTask.CompletedTask;
    }
}
