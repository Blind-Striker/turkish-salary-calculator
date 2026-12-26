using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Tests.Parity;

/// <summary>
/// JSON metadata for the messages of the Angular calculator and for the recorded scenarios.
/// </summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AngularCliResponse))]
[JsonSerializable(typeof(RecordedLine))]
[JsonSerializable(typeof(string[]))]
internal sealed partial class ParityJsonContext : JsonSerializerContext;
