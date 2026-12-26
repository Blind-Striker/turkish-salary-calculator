using System.Collections.Immutable;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Names a set of parameters, so that a result can say which one it used.
/// </summary>
internal static class ParameterRevision
{
    /// <summary>Six bytes are twelve digits: enough to tell the sets of one company apart, and short enough for a report.</summary>
    private const int BytesOfHash = 6;

    private static readonly SalaryCalculatorJsonContext Context = new(new JsonSerializerOptions(SalaryCalculatorJsonContext.Default.Options)
    {
        Converters = { new PlainDecimalConverter() },
    });

    /// <summary>The parameters inside the library change only with its version.</summary>
    public static string OfEmbedded()
        => "embedded " + typeof(ParameterRevision).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

    /// <summary>The hash of both files as the library would write them, so it is the same wherever the data came from.</summary>
    public static string OfCustom(ImmutableArray<YearParameter> years, PayrollConstants constants)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(new YearsFile(ParameterValidator.FormatVersion, years), Context.YearsFile));
        hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(ConstantsFile.From(ParameterValidator.FormatVersion, constants), Context.ConstantsFile));

        return "custom " + Convert.ToHexStringLower(hash.GetHashAndReset().AsSpan(0, BytesOfHash));
    }

    /// <summary>
    /// Writes equal numbers alike. A <c>decimal(18,2)</c> column gives 33030.00 for the 33030 of a file.
    /// </summary>
    private sealed class PlainDecimalConverter : JsonConverter<decimal>
    {
        /// <summary>A division by this 1 drops the zeros at the end, because the quotient gets the shortest scale that is exact.</summary>
        private const decimal One = 1.0000000000000000000000000000m;

        public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => reader.GetDecimal();

        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) => writer.WriteNumberValue(value / One);
    }
}
