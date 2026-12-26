using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// Reads a parameter file from its source into its record, with source-generated JSON.
/// </summary>
internal sealed class JsonLoader(IParameterSource source)
{
    public Result<T> Load<T>(JsonTypeInfo<T> typeInfo)
        where T : class
    {
        var text = source.ReadText();

        return text.IsSuccess ? Deserialize(text.Value, typeInfo) : Result<T>.Failure(text.Errors);
    }

    private Result<T> Deserialize<T>(string json, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        try
        {
            return JsonSerializer.Deserialize(json, typeInfo) is { } value
                ? Result<T>.Success(value)
                : Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Deserialization of '{source.Name}' returned null.");
        }
        catch (JsonException exception)
        {
            return Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Failed to deserialize '{source.Name}': {exception.Message}", exception);
        }
    }
}
