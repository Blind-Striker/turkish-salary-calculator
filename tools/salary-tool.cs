#!/usr/bin/env -S dotnet --
#:project ./Turkish.HRSolutions.Tools/Turkish.HRSolutions.Tools.csproj
#:property TargetFramework=$(LatestTargetFramework)

return await Turkish.HRSolutions.Tools.ToolApp.RunAsync(args).ConfigureAwait(false);
