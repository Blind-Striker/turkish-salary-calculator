using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Identifiers;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Services;

/// <summary>
/// Which minimum living allowance (AGI) rate a family gets.
/// </summary>
internal static class AgiRatePolicy
{
    public static decimal Find(IReadOnlyList<AgiConstant> options, SpouseStatus spouse, int numberOfChildren)
    {
        AgiConstant? nearest = null;

        // Without a spouse, supported children count as they do beside a working spouse, who adds nothing either.
        var type = spouse == SpouseStatus.Unmarried && numberOfChildren > 0 ? SpouseStatus.WorkingKey : spouse.EffectiveAgiTypeKey;

        for (var i = 0; i < options.Count; i++)
        {
            var option = options[i];
            if (!option.Type.Equals(type, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (option.Covers(numberOfChildren))
            {
                return option.Rate;
            }

            if (nearest is null || Math.Abs(option.Children - numberOfChildren) < Math.Abs(nearest.Children - numberOfChildren))
            {
                nearest = option;
            }
        }

        return nearest?.Rate ?? 0m;
    }
}
