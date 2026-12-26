using BenchmarkDotNet.Running;
using Turkish.HRSolutions.SalaryCalculator.Performance.Tests;

_ = await BenchmarkSwitcher.FromAssembly(typeof(YearBenchmarks).Assembly).RunAsync(args).ConfigureAwait(false);
