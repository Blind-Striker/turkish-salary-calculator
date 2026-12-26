using System.Text.Json.Serialization.Metadata;
using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Common.Results;

namespace Turkish.HRSolutions.SalaryCalculator.Infrastructure;

/// <summary>
/// Reads a parameter file from its source into its record, with source-generated JSON.
/// </summary>
internal sealed class JsonLoader(IParameterSource source)
{
    public Result<T> Load<T>(JsonTypeInfo<T> typeInfo)
        where T : class
    {
        var faults = new ParameterFaults();

        return new ParameterReader(faults).Read(source, typeInfo) is { } value ? Result<T>.Success(value) : Result<T>.Failure(faults.Errors);
    }
}
