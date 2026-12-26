using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// Reads a parameter file into its record with source-generated JSON.
/// </summary>
internal static class JsonLoader
{
    public static Result<T> Load<T>(IParameterSource source, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        var text = source.ReadText();

        return text.IsSuccess ? Deserialize(text.Value, typeInfo, source.Name) : Result<T>.Failure(text.Errors);
    }

    public static Result<T> Deserialize<T>(string json, JsonTypeInfo<T> typeInfo, string sourceName)
        where T : class
    {
        try
        {
            return JsonSerializer.Deserialize(json, typeInfo) is { } value
                ? Result<T>.Success(value)
                : Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Deserialization of '{sourceName}' returned null.");
        }
        catch (JsonException exception)
        {
            return Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Failed to deserialize '{sourceName}': {exception.Message}", exception);
        }
    }
}
