namespace Turkish.HRSolutions.SalaryCalculator.Common.Results;

/// <summary>
/// Unified error codes for all validation, calculation, and configuration errors.
/// Codes are grouped by category using number ranges for organization.
/// </summary>
/// <remarks>
/// <para>Range mapping to HTTP status codes (used by API layer):</para>
/// <list type="bullet">
/// <item><description>1000-3999 (Input/Config validation) → 400 Bad Request</description></item>
/// <item><description>4000-4999 (Calculation runtime) → 422 Unprocessable Entity</description></item>
/// <item><description>5000+ (Parameters/Infrastructure) → 500 Internal Server Error</description></item>
/// </list>
/// </remarks>
public enum ErrorCode
{
    // ═══════════════════════════════════════════════════════════════
    // Input Validation (1000-1999)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>Year is required but was not specified.</summary>
    YearNotSpecified = 1000,

    /// <summary>Year parameter not found for the specified year.</summary>
    YearNotSupported = 1001,

    /// <summary>Salary amount must be greater than zero.</summary>
    InvalidSalaryAmount = 1002,

    /// <summary>Worked days must be between 0 and 30.</summary>
    InvalidWorkedDays = 1003,

    /// <summary>R&amp;D days cannot exceed worked days.</summary>
    RnDDaysExceedWorkedDays = 1004,

    /// <summary>Monthly inputs must cover exactly 12 months.</summary>
    InvalidMonthCount = 1007,

    /// <summary>R&amp;D days cannot be negative.</summary>
    InvalidRnDDays = 1009,

    /// <summary>Employee type identifier is not valid or not recognized.</summary>
    InvalidEmployeeType = 1010,

    /// <summary>The calculation mode is not one of the known modes.</summary>
    InvalidCalculationMode = 1011,

    /// <summary>The monthly inputs are not January to December in order.</summary>
    InvalidMonthOrder = 1012,

    /// <summary>The disability degree is not defined.</summary>
    InvalidDisabilityDegree = 1013,

    /// <summary>The education type is not defined.</summary>
    InvalidEducationType = 1014,

    /// <summary>The sector of the employer discount is not one of the known sectors.</summary>
    InvalidEmployerSector = 1015,

    /// <summary>The employee type does not exist in a month with work, because its incentive had not started or has ended.</summary>
    EmployeeTypeNotAvailable = 1016,

    /// <summary>The number of children cannot be negative.</summary>
    InvalidNumberOfChildren = 1017,

    // ═══════════════════════════════════════════════════════════════
    // Input Structure - FillForward/FillBackward (2000-2999)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>FillForward: First entry must be January.</summary>
    FillForwardMustStartWithJanuary = 2000,

    /// <summary>FillForward: Entries must be in chronological order.</summary>
    FillForwardNonSequentialMonths = 2001,

    /// <summary>FillBackward: Last entry must be December.</summary>
    FillBackwardMustEndWithDecember = 2002,

    /// <summary>FillBackward: Entries must be in chronological order.</summary>
    FillBackwardNonSequentialMonths = 2003,

    /// <summary>FillForward/FillBackward requires at least one entry.</summary>
    FillNoEntries = 2004,

    // ═══════════════════════════════════════════════════════════════
    // Configuration Warnings (3000-3999)
    // The request names a setting that has no effect.
    // ═══════════════════════════════════════════════════════════════

    /// <summary>Education exemption only applies to R&amp;D 5746 employee types.</summary>
    EducationExemptionNotApplicable = 3002,

    /// <summary>R&amp;D days only apply to R&amp;D employee types.</summary>
    RnDDaysNotApplicable = 3005,

    /// <summary>AGI is not applicable for this configuration.</summary>
    AgiNotApplicable = 3006,

    /// <summary>The employer discount on the SGK premium is not applicable for this configuration.</summary>
    EmployerDiscountNotApplicable = 3007,

    /// <summary>AGI included in net applies only to a search from net to gross in a year with AGI.</summary>
    AgiIncludedInNetNotApplicable = 3008,

    /// <summary>The state does not support a working pensioner with incentive 6111, 17103 or 27103.</summary>
    IncentiveNotApplicable = 3009,

    // ═══════════════════════════════════════════════════════════════
    // Calculation Runtime (4000-4999)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>Calculation produced an unexpected result.</summary>
    CalculationFailed = 4002,

    // ═══════════════════════════════════════════════════════════════
    // Parameters (5000-5999)
    // The wages, brackets or rates cannot be used. The parameters are refused before the first calculation.
    // ═══════════════════════════════════════════════════════════════

    /// <summary>A wage, bracket, rate or type cannot be right. The message names its place, the rule and the value.</summary>
    InvalidParameter = 5000,

    /// <summary>The parameter file has another format version than this library reads.</summary>
    UnsupportedParameterFormat = 5001,

    // ═══════════════════════════════════════════════════════════════
    // Infrastructure (6000-6999)
    // ═══════════════════════════════════════════════════════════════

    /// <summary>JSON deserialization failed.</summary>
    JsonDeserializationFailed = 6001,

    /// <summary>Failed to read file contents.</summary>
    FileReadFailed = 6002,

    /// <summary>Embedded resource not found in assembly.</summary>
    EmbeddedResourceNotFound = 6003,

    /// <summary>Configuration file not found at the specified path.</summary>
    ConfigurationFileNotFound = 6004,

    /// <summary>Configuration file is empty.</summary>
    ConfigurationFileEmpty = 6005,

    /// <summary>An unexpected error occurred.</summary>
    UnexpectedError = 6999,
}
