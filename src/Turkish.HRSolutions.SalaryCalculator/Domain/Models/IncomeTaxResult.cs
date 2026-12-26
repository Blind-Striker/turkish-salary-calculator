using System.Runtime.InteropServices;

namespace Turkish.HRSolutions.SalaryCalculator.Domain.Models;

/// <summary>
/// An income tax amount and the brackets it was taken from. Applied brackets are always neighbours, so a range of the
/// year's brackets names them without a list.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct IncomeTaxResult(decimal Amount, int FirstSlice, int SliceCount);
