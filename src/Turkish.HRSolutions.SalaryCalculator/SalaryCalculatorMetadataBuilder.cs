using Turkish.HRSolutions.SalaryCalculator.Application.Parameters;
using Turkish.HRSolutions.SalaryCalculator.Application.Services;
using Turkish.HRSolutions.SalaryCalculator.Infrastructure.Services;

namespace Turkish.HRSolutions.SalaryCalculator;

/// <summary>
/// Static entry point for the Turkish Salary Calculator Metadata service.
/// Provides lightweight access to calculator metadata without full calculation capabilities.
/// </summary>
/// <remarks>
/// <para>
/// Use this builder when you only need metadata such as:
/// </para>
/// <list type="bullet">
/// <item><description>Available years for dropdown population</description></item>
/// <item><description>Employee types for UI selection</description></item>
/// <item><description>Education types for R&amp;D configuration</description></item>
/// <item><description>Capability checks for dynamic form behavior</description></item>
/// </list>
/// </remarks>
/// <example>
/// <code>
/// // Get metadata with default embedded resources
/// var metadata = SalaryCalculatorMetadataBuilder.Create();
///
/// // Populate dropdowns
/// var years = metadata.GetAvailableYears();
/// var employeeTypes = metadata.GetEmployeeTypes();
///
/// // Check capabilities for dynamic UI
/// var caps = metadata.GetCapabilities(2026, EmployeeTypeId.Teknokent4691);
/// if (caps.IsSuccess &amp;&amp; caps.Value.IsAvailable(Capability.RnDDaysInput))
/// {
///     // Show the field for R&amp;D days
/// }
/// </code>
/// </example>
public static class SalaryCalculatorMetadataBuilder
{
    /// <summary>
    /// Creates the metadata of the library's parameters, or of your own.
    /// </summary>
    /// <param name="parameters">The parameters of the calculator that the metadata describes, or null for those that ship with the library.</param>
    public static ISalaryCalculatorMetadata Create(SalaryParameters? parameters = null) => new SalaryCalculatorMetadataService(parameters ?? SalaryParameters.Embedded);
}
