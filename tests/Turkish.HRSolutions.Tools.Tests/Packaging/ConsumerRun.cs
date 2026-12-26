namespace Turkish.HRSolutions.Tools.Tests.Packaging;

/// <summary>One run of the .NET command line or of the consumer: its exit code and its combined output.</summary>
/// <param name="ExitCode">The exit code.</param>
/// <param name="Output">Standard output and standard error together.</param>
public sealed record ConsumerRun(int ExitCode, string Output);
