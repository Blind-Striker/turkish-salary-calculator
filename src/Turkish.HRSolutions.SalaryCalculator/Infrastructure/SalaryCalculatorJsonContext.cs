using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// JSON metadata of the two parameter files. The library only reads them, so no serialization code is generated.
/// </summary>
[JsonSourceGenerationOptions(GenerationMode = JsonSourceGenerationMode.Metadata)]
[JsonSerializable(typeof(YearParameters))]
[JsonSerializable(typeof(ConstantParameters))]
internal sealed partial class SalaryCalculatorJsonContext : JsonSerializerContext;
