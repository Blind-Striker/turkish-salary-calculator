using System.Runtime.CompilerServices;

namespace Turkish.HRSolutions.Tools.Tests;

internal static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Initialize()
    {
        UseProjectRelativeDirectory("Snapshots");
    }
}
