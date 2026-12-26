using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

/// <summary>
/// Reads a parameter file that ships inside the library.
/// </summary>
internal sealed class EmbeddedParameterSource(string fileName) : IParameterSource
{
    /// <inheritdoc />
    public string Name { get; } = "Turkish.HRSolutions.SalaryCalculator.Assets." + fileName;

    /// <inheritdoc />
    public Result<string> ReadText()
    {
        var assembly = typeof(EmbeddedParameterSource).Assembly;
        using var stream = assembly.GetManifestResourceStream(Name);
        if (stream is null)
        {
            return Error.Infrastructure(ErrorCode.EmbeddedResourceNotFound, $"Embedded resource '{Name}' not found in assembly '{assembly.FullName}'.");
        }

        using var reader = new StreamReader(stream);
        return Result<string>.Success(reader.ReadToEnd());
    }
}
