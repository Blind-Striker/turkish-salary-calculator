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

## Analyzers

Every warning is an error, in every project. The rules are those of opencode-sdk-dotnet.

1. Correct the code.
2. When a rule and a contract really conflict, add one entry to the arbitration section of `.editorconfig`. It names the
   file, the reason and the contract that wins. The rule stays on everywhere else.
3. A suppression of any kind follows the suppression policy in [slop-review.md](slop-review.md#suppression-policy).

Language and analysis versions are pinned to numbers. `latest` means something else on every machine.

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
