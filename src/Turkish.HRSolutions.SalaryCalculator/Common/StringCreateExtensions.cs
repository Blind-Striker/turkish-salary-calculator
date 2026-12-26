#if !NET
// string.Create(IFormatProvider, ref DefaultInterpolatedStringHandler) is missing here, and Polyfill has no replacement (ADR-0007).
namespace Turkish.HRSolutions.SalaryCalculator.Common;

/// <summary>
/// Gives the old targets the <c>string.Create</c> that formats an interpolated string with a culture.
/// </summary>
internal static class StringCreateExtensions
{
    extension(string)
    {
        public static string Create(IFormatProvider provider, FormattableString text) => text.ToString(provider);
    }
}
#endif
