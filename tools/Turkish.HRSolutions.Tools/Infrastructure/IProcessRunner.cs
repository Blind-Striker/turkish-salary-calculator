namespace Turkish.HRSolutions.Tools.Infrastructure;

/// <summary>Runs external processes for repository tooling, capturing stdout bytes and stderr text.</summary>
internal interface IProcessRunner
{
    /// <summary>Runs the process to completion, capturing stdout bytes and stderr text; never throws on a nonzero exit.</summary>
    public Task<ProcessResult> RunAsync(string fileName, IReadOnlyList<string> arguments, string workingDirectory,
        CancellationToken cancellationToken);
}
