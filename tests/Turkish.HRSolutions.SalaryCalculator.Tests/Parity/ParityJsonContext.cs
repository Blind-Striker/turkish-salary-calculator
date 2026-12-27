using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// JSON metadata for the recorded scenarios and their monthly amounts.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(MonthOutput))]
[JsonSerializable(typeof(RecordedLine))]
[JsonSerializable(typeof(string[]))]
internal sealed partial class ParityJsonContext : JsonSerializerContext;
