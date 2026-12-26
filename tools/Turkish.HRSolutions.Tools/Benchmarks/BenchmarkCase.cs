namespace Turkish.HRSolutions.Tools.Benchmarks;

/// <summary>One measured benchmark: its name with the parameters, the runtime, the bytes and the median time.</summary>
public sealed record BenchmarkCase(string Runtime, string Name, long Bytes, double Nanoseconds)
{
    /// <summary>The BenchmarkDotNet version of the run that measured it.</summary>
    public string BenchmarkDotNetVersion { get; init; } = Unknown;

    /// <summary>The operating system, the processor and the SDK of the machine that measured it.</summary>
    public string Host { get; init; } = $"{Unknown}; {Unknown}; SDK {Unknown}";

    internal const string Unknown = "unknown";
}
