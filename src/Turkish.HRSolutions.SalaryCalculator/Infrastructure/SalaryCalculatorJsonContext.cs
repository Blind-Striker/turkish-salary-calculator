using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// JSON metadata of the two parameter files. The library only reads them, so no serialization code is generated.
/// A missing value, null, an unknown name and a name that stands twice are errors, because a rate that is silently zero, or
/// not the one that was meant, gives a wrong payroll.
/// </summary>
[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Metadata,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    AllowDuplicateProperties = false)]
[JsonSerializable(typeof(YearParameters))]
[JsonSerializable(typeof(ConstantParameters))]
internal sealed partial class SalaryCalculatorJsonContext : JsonSerializerContext;
