using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Exporters.Json;
using BenchmarkDotNet.Jobs;
using BenchmarkDotNet.Running;
using Turkish.HRSolutions.SalaryCalculator.Performance.Tests;

// The full JSON report is what check-allocations and compare-benchmarks read.
// A benchmark does not change the power plan of the machine that it runs on.
var config = DefaultConfig.Instance.AddDiagnoser(MemoryDiagnoser.Default).AddExporter(JsonExporter.Full)
    .AddJob(Job.Default.DontEnforcePowerPlan().AsMutator());
var summaries = await BenchmarkSwitcher.FromAssembly(typeof(YearBenchmarks).Assembly).RunAsync(args, config).ConfigureAwait(false);

// BenchmarkDotNet ends with success when a benchmark throws or the filter finds nothing.
return summaries.Any() && summaries.All(static summary => !summary.HasCriticalValidationErrors && summary.Reports.All(static report => report.Success)) ? 0 : 1;
