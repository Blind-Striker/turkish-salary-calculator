# Quality gates

Date: 2026-12-26

## The check

A change is complete when `CI result` is green. Before you open a pull request, run the same check from the repository
root:

```bash
dotnet tool run slopwatch analyze --exclude "external/**" --fail-on warning
dotnet format whitespace --verify-no-changes
dotnet format style --verify-no-changes --severity warn
dotnet build --configuration Release
dotnet test --configuration Release --no-build
dotnet run --file tools/salary-tool.cs -- verify-clones
```

A fresh clone is prepared once with `dotnet tool restore` and
`(cd tools/jscpd && bun install --frozen-lockfile --ignore-scripts)`.

"It builds" and "it works" are two claims. Say which one you checked, and report a check that failed or was not run.

## Analyzer policy

This section is the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/quality-gates.md#analyzer-policy),
without what has no counterpart here: net472 (not yet), SourceLink and web packing details, and records of its research.

The analyzer wall is fail-closed and final. Build owns compiler, SDK CA, third-party analyzer,
source-generator, and build-enforceable IDE diagnostics; the warning-level style formatter owns
Roslyn rules classified `EnforceOnBuild.Never` plus deterministic import organization. Do not
relitigate or broadly weaken either side to make a change pass. Redundant rules are deliberate where
their coverage differs or supplies defense in depth. When a rule misfires on valid code, use a
narrowly scoped per-rule arbitration comment that names the winning rule or contract; never roll
back the policy globally. `.editorconfig` contains the established pattern. A suppression of any
kind follows the suppression policy in [slop-review.md](slop-review.md#suppression-policy).

- A rule that cannot fire here but still costs build time is switched off compilation-wide in the
  repository-root `.globalconfig`, with the same winner-naming reason and a removal trigger. A
  file-scoped `.editorconfig` severity hides the diagnostic, but the analyzer still runs: Roslyn
  skips an analyzer only when all its diagnostics are off for the whole compilation.
- `LangVersion=15.0` and `AnalysisLevel=11.0` are deliberate numeric pins. Never replace either
  with `latest`.
- `GenerateDocumentationFile=true` is load-bearing because CLI builds do not report IDE0005
  consistently without it. Keep the adjacent guard comment in `Directory.Build.props`.
- Analyzer package currency is manual. Since SDK 9, the build does not warn reliably when the
  pinned NetAnalyzers package falls behind the SDK; deliberate analyzer-package updates own that
  comparison explicitly.
- Repository-wide analyzer packages inherit into every project, and global warning escalation has
  no `WarningsNotAsErrors` escape. MSBuild task warnings escalate too (`MSBuildTreatWarningsAsErrors`).
- Product code uses `ConfigureAwait(false)`, triple-enforced by CA2007, MA0004 in `Always` mode,
  and VSTHRD111. Tests are exempt from all three rules.
- `CA1502` attributes local functions declared in top-level statements to the compiler-generated
  `Main`, so a top-level `Program.cs` accumulates every mode's dispatch complexity onto one
  method. Split the dispatch into a named class instead of arbitrating the rule.

### The shape of an arbitration

One entry in the last section of `.editorconfig`, for the narrowest set of files:

```ini
# CA1716 flags Error as a Visual Basic keyword; Visual Basic callers write [Error], C# and F# callers are unaffected.
# Winner: the name that the Result pattern is known by; CA1716 remains enabled for every other file.
[src/Turkish.HRSolutions.SalaryCalculator/Common/Results/Error.cs]
dotnet_diagnostic.CA1716.severity = none
```

It says why the rule is wrong **for this code**, which contract wins, and that the rule stays on elsewhere.

## Copied code

`verify-clones` compares with the baselines in `tools/jscpd/`. Remove the copy; accept it with `--update-baseline` only
when two pieces look alike and change for different reasons. When copies leave, update the baseline, so that they cannot
come back.

## Native AOT

A trim or AOT warning is an error and is never suppressed. Annotate the type or remove the reflection. CI publishes
`tests/…AotConsumer` natively with the whole library in it and runs it: calculators
from the embedded parameters, from files and from dependency injection, in every mode.

```bash
dotnet publish tests/Turkish.HRSolutions.SalaryCalculator.AotConsumer -c Release -f net11.0 -r linux-x64 -o .scratchpad/aot
.scratchpad/aot/Turkish.HRSolutions.SalaryCalculator.AotConsumer
```

## Speed and memory

**Memory is a gate.** `allocation-baseline.tsv` holds the bytes of every benchmark on both runtimes. The CI job "Memory" measures all of
them and `check-allocations` fails on more than 16 bytes in either direction, and on a benchmark that only one side knows. A gain is
recorded too, so that it stays. A dry run (`--job dry`) is no evidence: its single call counts the warm-up. After a renamed or
removed benchmark, delete its line. `AllocationTests` and the native program say the same without BenchmarkDotNet for
their employees: a year stays below 6,000 bytes. Work that stops and starts again in many brackets costs a few lists more. Give every
run a folder of its own, because a report of an earlier run would count too.

```bash
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Performance.Tests -c Release -f net11.0 -- \
  --filter '*' --job short --runtimes net10.0 net11.0 --artifacts .benchmarks/after

dotnet run --file tools/salary-tool.cs -- check-allocations .benchmarks/after
dotnet run --file tools/salary-tool.cs -- check-allocations .benchmarks/after --update-baseline
```

**Speed is measured, not gated**, because a shared build machine is too noisy. A pull request that is about speed measures both
versions on one quiet machine, one after the other, and shows the table. [Performance](performance.md) keeps the results.

```bash
dotnet run --file tools/salary-tool.cs -- compare-benchmarks .benchmarks/before .benchmarks/after
```

## New gates

Every additional mechanism must name a consumer or a concrete failure it prevents. Take the simplest thing that prevents it: a type, a
setting, a sentence. Write its cost in the pull request.
