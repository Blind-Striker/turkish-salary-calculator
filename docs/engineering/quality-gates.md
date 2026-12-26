# Engineering Quality Gates

Date: 2026-12-26

Canonical quality policy for product code, repository tooling, tests, analyzers,
performance evidence, and completion claims.

This is the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/quality-gates.md).
Only names, tools and measured numbers differ, and what has no counterpart here is left out; the last section lists it.
"Only in this repository" is our own.

## Assurance posture

The repository is defensive and fail-closed by default. Guard public preconditions and local
representability, assert internal invariants, and fail loudly rather than guess.

Assurance intensity follows blast radius:

1. The shipped library receives the strongest evidence: amounts against the law, the public API, every target framework,
   and native AOT.
2. The parameter files are protected by reviewed diffs, by a source for each number, and by witnesses that notice every
   wrong one (`testing.md`).
3. Repository tooling internals receive targeted evidence for their actual consumers and known
   lossy seams. Every additional mechanism must name a consumer or a concrete failure it prevents.

The testing posture is deliberately strict: observation-based gates, deterministic tests, fakes
only for published contracts, TUnit on Microsoft.Testing.Platform, a real process where
the process boundary is the subject, and tests on three operating systems. A flaky test is fixed at its
root cause. It is never retried, given a wider bound, or quarantined.

## Analyzer policy

The analyzer wall is fail-closed and final. Build owns compiler, SDK CA, third-party analyzer,
source-generator, and build-enforceable IDE diagnostics; the warning-level style formatter owns
Roslyn rules classified `EnforceOnBuild.Never` plus deterministic import organization. Do not
relitigate or broadly weaken either side to make a change pass. Redundant rules are deliberate where
their coverage differs or supplies defense in depth. When a rule misfires on valid code, use a
narrowly scoped per-rule arbitration comment that names the winning rule or contract; never roll
back the policy globally. `.editorconfig` contains the established pattern ([example](#the-shape-of-an-arbitration)). A suppression of any
kind follows the suppression policy in [slop-review.md](slop-review.md#suppression-policy).

- A rule that cannot fire here but still costs build time is switched off compilation-wide in the
  repository-root `.globalconfig`, with the same winner-naming reason and a removal trigger. A
  file-scoped `.editorconfig` severity hides the diagnostic, but the analyzer still runs: Roslyn
  skips an analyzer only when all its diagnostics are off for the whole compilation.
- `LangVersion=15.0` and `AnalysisLevel=11.0` are deliberate numeric pins. Never replace either
  with `latest`.
- C# 15 on net472 is unsupported by the platform documentation but deliberate repository practice,
  enabled by source polyfills. Future language changes move the numeric pin intentionally.
- `GenerateDocumentationFile=true` is load-bearing because CLI builds do not report IDE0005
  consistently without it. Keep the adjacent guard comment in `Directory.Build.props`.
- Analyzer package currency is manual. Since SDK 9, the build does not warn reliably when the
  pinned NetAnalyzers package falls behind the SDK; deliberate analyzer-package updates own that
  comparison explicitly.
- Repository-wide analyzer packages inherit into every project, and global warning escalation has
  no `WarningsNotAsErrors` escape. No project has a `NoWarn` row,
  so build mechanically owns enabled warning/error diagnostics from every third-party analyzer.
- MSBuild task warnings escalate too (`MSBuildTreatWarningsAsErrors`): `TreatWarningsAsErrors`
  reaches only the compiler, so a warning a target or task raises, such as SourceLink's missing
  commit, would otherwise pass. The pack step names the package project, because a whole-solution
  pack reaches the web playground's non-packable warning.
- Product code uses `ConfigureAwait(false)`, triple-enforced by CA2007, MA0004 in `Always` mode,
  and VSTHRD111. Tests are exempt from all three rules.
- `CA1502` attributes local functions declared in top-level statements to the compiler-generated
  `Main`, so a top-level `Program.cs` accumulates every mode's dispatch complexity onto one
  method. Split the dispatch into a named class instead of arbitrating the rule.

## Completion gate

"Builds" and "works" are different claims. A change is complete when the CI its pull request
triggers is green: the lint job, the three operating-system legs, the live Angular comparison, the native AOT program and
the memory check. What a merge requires is in `workflow.md`.

Before a pull request opens, run the local check from the repository root. It catches failures
before they cost a CI run. A current handoff may add scope-specific checks but cannot weaken it.

```bash
dotnet tool run slopwatch analyze --exclude ".scratchpad/**,external/**" --fail-on warning
dotnet build --configuration Release
dotnet format whitespace --verify-no-changes --no-restore
dotnet format style --verify-no-changes --no-restore --severity warn
dotnet run --file tools/salary-tool.cs -- verify-clones
dotnet test --configuration Release --no-build
```

Extra steps by scope:

- a packaging, publishing, trim, AOT, JSON or public type change also publishes and runs the native program (below);
- a change of the calculation or of what a result holds also runs the memory check (below);
- a change of the parity scenarios or of `external/maas-hesaplama` also runs the live comparison
  ([testing.md](testing.md#commands)).

Any local test run, check or gate, runs on an otherwise idle machine: a concurrent build, package install or second gate
on the same machine can turn a measurement red without any change to the code. A red result is recorded before any rerun.

A change limited to Markdown, `LICENSE`, and the files under `.github/` other than build inputs
(workflows, issue and pull request templates) needs no local check; CI still runs. The README is an exception: its
examples are compared with a test, so it needs `dotnet test -c Release`.

A fresh clone or worktree is prepared once before its first local check. `dotnet tool restore` makes the repository's
local tools, slopwatch among them, available, and the second line installs the clone detector:

```bash
dotnet tool restore
(cd tools/jscpd && bun install --frozen-lockfile --ignore-scripts)
```

Slopwatch excludes local scratch work and checked-out upstream submodules because neither is
repository-authored product surface. A failed, skipped, weakened, or unrun gate must be reported
honestly.

Agent sessions also get Slopwatch's verdict while they edit. A Claude Code `PostToolUse` hook in
`.claude/settings.json`, a Codex one in `.codex/hooks.json` and an opencode plugin in
`.opencode/plugins/slopwatch-gate.ts` all run
the manifest's Slopwatch in `--hook` mode after every file edit, and hand its report to the model.
That report covers every uncommitted change, so an earlier violation keeps reappearing until it is
fixed. None of them undoes the edit or replaces the gate above. Codex runs the hook only after you trusted the project and
the hook, and in a linked worktree it reads the hook from the main checkout.

The build is the semantic analyzer wall: compiler diagnostics, build-enforceable IDE rules, SDK CA
rules, third-party analyzers, and source-generator diagnostics run there for every target
compilation. The local gate builds with the wall on. CI runs it once, in the lint job's Linux
build, which sets `IncludeNet472Tests` so the Windows-only net472 test target is analyzed too;
the three OS legs build with `RunAnalyzers=false`. Every OS compiles the same LF-normalized
sources for the same targets, apart from that net472 test target, so running the analyzers again in each leg would find
nothing new and cost most of its build time.
The whitespace pass separately retains UTF-8, LF, final-newline, trailing-whitespace, and
syntax-whitespace enforcement. The warning-level style pass retains deterministic import
organization and every configured Roslyn style error, including rules classified
`EnforceOnBuild.Never`, without rerunning the SDK CA and third-party analyzer set. It deliberately
uses no diagnostic allow-list so future warning/error style rules remain covered automatically.

`CI result` is the one check that a merge names. It reads the jobs of its run and asks for each one by name, so a job that
never got a machine, or that was renamed or removed, is a failure and not a silence.

## Clone gate

Each scope's jscpd run is bounded to 10 minutes and fails the gate naming the scope if exceeded;
cancelling the tool cancels that run.

The detector ignores using directives and three anchored argument-guard lines: the one-field
constructor assignment `_name = name ?? throw new ArgumentNullException(nameof(name));`,
`ArgumentNullException.ThrowIfNull(name);` and `ArgumentException.ThrowIfNullOrWhiteSpace(name);`.
They carry no logic, so a guard prelude alone is never a clone, while a duplicated body around it
still is. jscpd skips an ignore pattern it cannot compile (it rejects backreferences) without
failing, so the detector's tests prove that each pattern takes effect in a real run. A baseline
entry that matches no clone fails the gate like a new clone does.

The lint job runs `dotnet run --file tools/salary-tool.cs -- verify-clones`: the pinned jscpd in
`tools/jscpd/`, installed with Bun from its own lockfile, at a 50-token minimum over five
scopes: `src/`, `tests/`, `tools/`, `playground/` and `sandbox/`. Each is gated against its committed baseline in
`tools/jscpd/`: a clone a baseline does not hold fails the job, `tools/` also fails above 3%
duplicated lines, and `tests/` above 1.5%. The tests ceiling is the measurement plus 0.25 points,
rounded up to the next 0.5%, and it only ever falls: a change that removes test clones lowers it
to that value when it is lower than the current ceiling. A failure names each new clone with its
two `file:line` ranges and its size in tokens.

`verify-clones --update-baseline` rewrites the baselines, mechanically. A pull request whose baseline
gains a fingerprint or a higher count accounts for each gain in its body, the same way a new
suppression is called out. A duplicate that existed before and that the change only moved, renamed
or re-tokened maps to the old fingerprint it replaces, with the fragments' locations before and
after. Any other gain is a new clone: the body names the reason it stays and the change that will
remove it. A shrinking baseline needs no reason.

## Performance

Performance is a standing concern weighted by artifact. Shipped hot paths target speed and zero
avoidable allocation; tooling also avoids obvious redundant parsing, copying, buffering, and
enumeration. Do not speculate: performance claims are settled by benchmarks in
`tests/Turkish.HRSolutions.SalaryCalculator.Performance.Tests` with `MemoryDiagnoser` enabled.

Performance changes carry exact before/after evidence. Intentional contract costs, such as twelve immutable months in
every result, are not disguised as optimization opportunities. A claim quotes the exact bytes of the full JSON report, not
a rounded `KB`. Every `GlobalSetup` refuses a request that does not give the result it claims to measure.

Benchmark cadence follows scope. An increment-level check is targeted and cheap: filter to what the change touches and run
`--job short` (`--job Dry` first when requests or benchmark code changed); its exact allocation columns are the before/after comparison, and its
timings are indicative only — never quoted as evidence. The full suite under the default job runs
as milestone evidence when an arc of work completes, from a clean copy outside the repository. Whatever the tier,
before/after runs stay within one environment, one after the other on the same quiet machine, and
allocation is the primary comparison. Benchmarks run on the host's own power plan; a host that needs a stable plan for a
measurement window sets it itself. [Performance](performance.md) keeps the results.

**The allocation gate.** What the library allocates is compared with
`tests/Turkish.HRSolutions.SalaryCalculator.Performance.Tests/allocation-baseline.tsv`: one line per runtime and case, with
the bytes. The tolerance is 16 bytes. Its numbers come from CI's machines. `check-allocations` fails a case above its tolerance, and also one below it, so that
a saving is recorded and cannot be lost again. A measured case without a line fails, and so does an expected
case that was not measured. Time is never judged in CI. The CI job "Memory" measures every case on both runtimes on each
change; it does not use `--job dry`, because a dry run's single call counts the warm-up. `AllocationTests` and the native
program check the same limit without BenchmarkDotNet: a year of the plain cases stays below 6,000 bytes. Work that stops
and starts again in many brackets costs a few lists more.

Before each release the full suite runs for the release commit and for the release before it, on
one machine, and the comparison of allocation and time is read before the release is published. The first release has
nothing to compare with.

To record new numbers, download the run's artifact and write it with `--update-baseline`; then commit the file
and give the reason in the pull request.
After a renamed or removed benchmark, delete its line. Give every run a folder of its own, because a report of an earlier
run would count too.

```bash
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Performance.Tests -c Release -f net11.0 -- \
  --filter '*' --job short --runtimes net10.0 net11.0 --artifacts .benchmarks/<run-name>
dotnet run --file tools/salary-tool.cs -- check-allocations .benchmarks/<run-name>
dotnet run --file tools/salary-tool.cs -- compare-benchmarks .benchmarks/<before-run> .benchmarks/<after-run>

# Record the numbers of a CI run
gh run download <run-id> --name benchmarks --dir .benchmarks/ci/results
dotnet run --file tools/salary-tool.cs -- check-allocations .benchmarks/ci --update-baseline
```

`--runtimes` is load-bearing: it labels each case with the runtime name, and `check-allocations` and `compare-benchmarks`
join on exactly (runtime, case). A run without it is refused, and so is a run with a failed case. `compare-benchmarks`
fails when the two runs share no case, and prints the BenchmarkDotNet version and the host of each.

## Only in this repository

A year, a month or a type that the parameters do not know is refused; it never gets the numbers of its neighbour.

### The shape of an arbitration

One entry in the last section of `.editorconfig`, for the narrowest set of files:

```ini
# CA1716 flags Error as a Visual Basic keyword; Visual Basic callers write [Error], C# and F# callers are unaffected.
# Winner: the name that the Result pattern is known by; CA1716 remains enabled for every other file.
[src/Turkish.HRSolutions.SalaryCalculator/Common/Results/Error.cs]
dotnet_diagnostic.CA1716.severity = none
```

It says why the rule is wrong **for this code**, which contract wins, and that the rule stays on elsewhere.

### Native AOT

A trim or AOT warning is an error and is never suppressed. Annotate the type or remove the reflection. CI publishes
`tests/Turkish.HRSolutions.SalaryCalculator.AotConsumer` natively with the whole library in it and runs it: calculators
from the embedded parameters, from files and from dependency injection, in every mode.

```bash
dotnet publish tests/Turkish.HRSolutions.SalaryCalculator.AotConsumer -c Release -f net11.0 -r linux-x64 -o .scratchpad/aot
.scratchpad/aot/Turkish.HRSolutions.SalaryCalculator.AotConsumer
```

On Windows the publish needs the C++ linker: [developing-on-windows.md](developing-on-windows.md).

### The package

A project reference hides a file or a dependency that the package lacks, so the package itself is tried:

- **The lint job packs it with package validation,** which compares the public API of its assets with each other and with the
  previous release on nuget.org, `PackageValidationBaselineVersion` in the project file. A removed or changed public member fails the
  pack; a renamed parameter shows only in the API snapshot. The pack of a release is the final check. Once a release is on nuget.org,
  the next pull request moves the version there.
- **`Packaging/` in the tests of the tools packs it** into a feed of its own, and builds and runs a program that knows only that feed.
  The program restores offline, from the feed and from the packages that the build restored. The tests need the solution built
  first in the Release configuration, as the local check does, and they pack without the validation, so
  that they never need nuget.org.
- **Its README links the commit it was built from,** not `master`. `Directory.Build.targets` rewrites the packed copy only, and a pack
  without a known commit fails.

## Left out, and why

| Rule of opencode-sdk-dotnet | Why not here |
|---|---|
| The build warning for a runtime that the package does not support | Not now: the README names the supported versions |
| Two more tests of the packed README: byte for byte, and with backslashes | The README has no backslash and no image, and the task that writes it is the original's |
| The packed consumer as a native program | The native program is a CI job of its own, from the project |
| A second validator for constraints that the server owns | No server |
| Reuse of a tested tree in the merge queue | No merge queue, by decision of the maintainer |
| The pinned server, its Bun and ripgrep, and the switch for another Bun | No server. Bun runs only the clone detector and the live comparison |
| The passes for service elections and native AOT in the test suite; the measured number of test modules | No test here loads a machine for minutes. The native program is a CI job of its own |
| Generator checks and formatting of generated output; the generated scope of the clone gate | Nothing is generated |
| The leg against the distributed server build | No server |
| Wire columns, sizes of fixtures, and generator benchmarks | A calculation has no wire and one size, a year; nothing is generated |

**Not now.** These could work here. Each one waits for the mistake that it would catch, because none has happened yet:

| Mechanism | What brings it here |
|---|---|
| The test roster: CI fails when a test project or framework did not run | A project that drops out of the solution unnoticed, or more test projects |
| Hang dumps, session time limits, saved test reports | A test run that hangs. Each job ends after 20 minutes at the latest |
| A weekly run of all benchmarks | More benchmarks than each change can measure; today it measures all of them |
| CI that is chosen by the changed paths | Waiting for CI on documents that costs real time |
| The benchmarks of single components and of a cold start | A regression that the benchmark of a whole year shows but does not explain |
| The guards over `DOTNET_CLI_HOME`, the playground and merge markers | A test that sets the variable, more playground apps, a marker that reaches `master` |
| The scan for comments that cite documents or plans | Tried: 870 lines, and it found nothing. The two cases before it were found in review |
