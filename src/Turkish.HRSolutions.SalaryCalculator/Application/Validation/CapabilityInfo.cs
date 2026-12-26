namespace Turkish.HRSolutions.SalaryCalculator.Application.Validation;

/// <summary>
/// Which settings have an effect for a year, an employee type and a pensioner status. A form can hide the others.
/// </summary>
/// <param name="DisabledCapabilities">The settings that have no effect. A calculation ignores them and adds a warning.</param>
public sealed record CapabilityInfo(Capability DisabledCapabilities)
{
    /// <summary>
    /// Gets a value indicating whether a specific capability is available.
    /// </summary>
    /// <param name="capability">The capability to check.</param>
    /// <returns>True if the capability is available; false if disabled.</returns>
    public bool IsAvailable(Capability capability) => !DisabledCapabilities.HasFlag(capability);

    /// <summary>
    /// Gets a value indicating whether all capabilities are available.
    /// </summary>
    public bool AllCapabilitiesAvailable => DisabledCapabilities == Capability.None;

    /// <summary>
    /// Gets the capabilities that are available (inverse of <see cref="DisabledCapabilities"/>).
    /// </summary>
    public Capability AvailableCapabilities => Capability.All & ~DisabledCapabilities;
}
