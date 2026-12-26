using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// Reads a parameter file from the disk, and says exactly why when it cannot.
/// </summary>
internal sealed class FileParameterSource(string path) : IParameterSource
{
    /// <inheritdoc />
    public string Name { get; } = path;

    /// <inheritdoc />
    public Result<byte[]> Read()
    {
        try
        {
            return Result<byte[]>.Success(File.ReadAllBytes(Name));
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
