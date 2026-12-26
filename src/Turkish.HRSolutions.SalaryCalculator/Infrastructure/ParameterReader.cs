using System.Buffers;
using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// Reads a parameter file into its record, with source-generated JSON. When it cannot, it returns null and adds the reason to the
/// faults.
/// </summary>
internal sealed class ParameterReader(ParameterFaults faults)
{
    private static ReadOnlySpan<byte> ByteOrderMark => [0xEF, 0xBB, 0xBF];

    public T? Read<T>(IParameterSource source, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        var bytes = source.Read();
        if (bytes.IsSuccess)
        {
            return Deserialize(source.Name, bytes.Value, typeInfo);
        }

        foreach (var error in bytes.Errors)
        {
            faults.Add(error);
        }

        return null;
    }

    /// <param name="name">What the messages call the text.</param>
    /// <param name="json">The content of a parameter file.</param>
    /// <param name="typeInfo">The metadata of the file.</param>
    public T? ReadText<T>(string name, string json, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        var buffer = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetByteCount(json));

        try
        {
            return Deserialize(name, buffer.AsSpan(0, Encoding.UTF8.GetBytes(json, buffer)), typeInfo);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private T? Deserialize<T>(string name, ReadOnlySpan<byte> json, JsonTypeInfo<T> typeInfo)
        where T : class
    {
        // The JSON reader refuses the mark that some editors put in front of a file.
        json = json.StartsWith(ByteOrderMark) ? json[ByteOrderMark.Length..] : json;

        if (json.Trim(" \t\r\n"u8).IsEmpty)
        {
            faults.Add(Error.Configuration(ErrorCode.ConfigurationFileEmpty, $"Parameter file is empty: '{name}'"));
            return null;
        }

        try
        {
            if (FindFormatVersion(json) is { } version && version != ParameterValidator.FormatVersion)
            {
                faults.Add(Error.Configuration(
                    ErrorCode.UnsupportedParameterFormat,
                    string.Create(CultureInfo.InvariantCulture, $"'{name}' has the format version {version}, but this library reads the format version {ParameterValidator.FormatVersion}.")));
                return null;
            }

            return JsonSerializer.Deserialize(json, typeInfo) ?? throw new JsonException("The file has no content but null.");
        }
        catch (JsonException exception)
        {
            faults.Add(Error.Infrastructure(ErrorCode.JsonDeserializationFailed, $"Failed to deserialize '{name}': {exception.Message}", exception));
            return null;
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
