using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// JSON metadata of the two parameter files. The library only reads them, so no serialization code is generated.
/// A missing value or null is an error, because a rate that is silently zero gives a wrong payroll. The two records check
/// their lists themselves.
/// </summary>
[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Metadata,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(YearParameters))]
[JsonSerializable(typeof(ConstantParameters))]
internal sealed partial class SalaryCalculatorJsonContext : JsonSerializerContext;
