namespace Turkish.HRSolutions.SalaryCalculatorApi.Contracts;

/// <summary>
/// Capability information for dynamic UI behavior.
/// </summary>
/// <param name="DisabledCapabilities">List of disabled capability codes.</param>
/// <param name="AvailableCapabilities">List of available capability codes.</param>
public sealed record CapabilitiesResponse(IReadOnlyList<string> DisabledCapabilities, IReadOnlyList<string> AvailableCapabilities);
