using System.Collections.Immutable;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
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

    /// <summary>The parameters inside the library change only with its version.</summary>
    public static string OfEmbedded()
        => "embedded " + typeof(ParameterRevision).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

    /// <summary>The hash of both files as the library would write them, so it is the same wherever the data came from.</summary>
    public static string OfCustom(ImmutableArray<YearParameter> years, PayrollConstants constants)
    {
        var context = SalaryCalculatorJsonContext.Default;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(new YearsFile(ParameterValidator.FormatVersion, years), context.YearsFile));
        hash.AppendData(JsonSerializer.SerializeToUtf8Bytes(ConstantsFile.From(ParameterValidator.FormatVersion, constants), context.ConstantsFile));

        return "custom " + Convert.ToHexStringLower(hash.GetHashAndReset().AsSpan(0, BytesOfHash));
    }
}
