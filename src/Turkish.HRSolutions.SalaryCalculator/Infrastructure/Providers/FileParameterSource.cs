using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure.Providers;

/// <summary>
/// Reads a parameter file from the disk, and says exactly why when it cannot.
/// </summary>
internal sealed class FileParameterSource(string path) : IParameterSource
{
    /// <inheritdoc />
    public string Name { get; } = path;

    /// <inheritdoc />
    public Result<string> ReadText()
    {
        try
        {
            var text = File.ReadAllText(Name);

            return string.IsNullOrWhiteSpace(text)
                ? Error.Configuration(ErrorCode.ConfigurationFileEmpty, $"Parameter file is empty: '{Name}'")
                : Result<string>.Success(text);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return Error.Configuration(ErrorCode.ConfigurationFileNotFound, $"Parameter file not found: '{Name}'") with { Exception = exception };
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return Error.Infrastructure(ErrorCode.FileReadFailed, $"Failed to read parameter file '{Name}': {exception.Message}", exception);
        }
    }
}
