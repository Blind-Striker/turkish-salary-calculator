using System.Text.Json.Serialization;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// JSON metadata of the two parameter files. The library writes them only for the revision, so no faster code for that is
/// generated.
/// A missing value, null, an unknown name and a name that stands twice are errors, because a rate that is silently zero, or
/// not the one that was meant, gives a wrong payroll.
/// </summary>
[JsonSourceGenerationOptions(
    GenerationMode = JsonSourceGenerationMode.Metadata,
    RespectNullableAnnotations = true,
    RespectRequiredConstructorParameters = true,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    AllowDuplicateProperties = false)]
[JsonSerializable(typeof(YearsFile))]
[JsonSerializable(typeof(ConstantsFile))]
internal sealed partial class SalaryCalculatorJsonContext : JsonSerializerContext;
