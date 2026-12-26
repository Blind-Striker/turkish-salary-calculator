using System.Globalization;
using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Application.Parameters;

/// <summary>
/// Where a value stands in the parameters, for example <c>yearParameters[2027].taxSlices[0].rate</c>.
/// </summary>
/// <remarks>Right data needs no text, so the text is made only when a fault asks for it.</remarks>
/// <param name="List">The name of the outer list or object.</param>
/// <param name="Index">The year in the list of years and the position in every other list, or null for the list itself.</param>
/// <param name="InnerList">The name of a list in the entry of the outer list, or null.</param>
/// <param name="InnerIndex">The position in the inner list, or null for the list itself.</param>
/// <param name="Property">The name of the value, or null for the entry itself.</param>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct ParameterPlace(string List, int? Index = null, string? InnerList = null, int? InnerIndex = null, string? Property = null)
{
    public ParameterPlace In(string innerList) => this with { InnerList = innerList };

    public ParameterPlace Entry(int index) => InnerList is null ? this with { Index = index } : this with { InnerIndex = index };

    public ParameterPlace At(string property) => this with { Property = property };

    /// <inheritdoc />
    public override string ToString() => string.Join('.', new[] { Name(List, Index), Name(InnerList, InnerIndex), Property }.OfType<string>());

    private static string? Name(string? list, int? index) => index is null ? list : string.Create(CultureInfo.InvariantCulture, $"{list}[{index}]");
}
