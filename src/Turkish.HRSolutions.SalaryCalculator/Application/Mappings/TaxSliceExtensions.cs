using Turkish.HRSolutions.SalaryCalculator.Application.Responses;
using Turkish.HRSolutions.SalaryCalculator.Domain.ValueObjects.Parameters;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Mappings;

internal static class TaxSliceExtensions
{
    /// <summary>
    /// Extension methods for mapping <see cref="TaxSlice"/> to various representations.
    /// </summary>
    extension(TaxSlice taxSlice)
    {
        /// <summary>
        /// Maps a <see cref="TaxSlice"/> to a <see cref="TaxSliceSnapshot"/>.
        /// </summary>
        public TaxSliceSnapshot ToSnapshot()
        {
            return new TaxSliceSnapshot
            {
                Rate = taxSlice.Rate,
                Ceil = taxSlice.Ceil,
            };
        }
    }
}
