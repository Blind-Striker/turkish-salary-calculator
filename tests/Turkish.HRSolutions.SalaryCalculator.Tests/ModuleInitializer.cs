using System.Runtime.CompilerServices;

namespace Turkish.HRSolutions.SalaryCalculator.Tests;

internal static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        UseProjectRelativeDirectory("Snapshots");
    }
}
