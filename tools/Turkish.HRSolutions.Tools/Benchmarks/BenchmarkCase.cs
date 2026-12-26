namespace Turkish.HRSolutions.Tools.Benchmarks;

/// <summary>One measured benchmark: its name with the parameters, the runtime, the bytes and the median time.</summary>
public sealed record BenchmarkCase(string Runtime, string Name, long Bytes, double Nanoseconds);
