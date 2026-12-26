using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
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

    private Result<T> Deserialize<T>(string text, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        try
        {
            var json = Encoding.UTF8.GetBytes(text);

            if (FindFormatVersion(json) is { } version && version != ParameterValidator.FormatVersion)
            {
                return Error.Configuration(
                    ErrorCode.UnsupportedParameterFormat,
                    string.Create(CultureInfo.InvariantCulture, $"'{source.Name}' has the format version {version}, but this library reads the format version {ParameterValidator.FormatVersion}."));
            }

            return JsonSerializer.Deserialize(json, typeInfo) is { } value
                ? Result<T>.Success(value)
                : Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Deserialization of '{source.Name}' returned null.");
        }
        catch (JsonException exception)
        {
            return Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Failed to deserialize '{source.Name}': {exception.Message}", exception);
        }
    }

    /// <summary>
    /// The format version, read before anything else, because the rest of another version is not what the reader expects. Null when
    /// the file names none; then the reader misses the property.
    /// </summary>
    private static int? FindFormatVersion(ReadOnlySpan<byte> json)
    {
        var reader = new Utf8JsonReader(json);
        reader.Read();

        while (reader.TokenType != JsonTokenType.EndObject && reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var isVersion = reader.ValueTextEquals("formatVersion"u8);
            reader.Read();

            if (isVersion)
            {
                return reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out var version) ? version : null;
            }

            reader.Skip();
        }

        return null;
    }
}
