# Testing Style — authoring tests

Date: 2026-12-26

Binding authorship style for every test in this repository. `quality-gates.md` owns the
current assurance posture and completion gates; operational build-out state belongs in
`../ROADMAP.md`. This document governs how tests are written inside that architecture and
applies `coding-style.md` to test code - test infrastructure is code and follows every rule
there. For the statics rule, a seam that a test helper receives as an argument counts as an injected
seam.

This is the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/testing-style.md),
with its section numbers. Only names and tools differ, and what has no counterpart here is left out; the last section
lists it. Section 9 is our own: how an amount is proven right.

## 1. A test protects the product

A test protects product behaviour or a failure that happened. If nobody can name what would
break unnoticed without it, do not write it, and delete it where it exists.

Prove every change, but do not keep every proof as a test. A new test stays only when it catches a
real defect that nothing else catches: not the compiler, an analyzer, a guard, an approved snapshot
or another test. "No new test" is a valid result when the pull request says how the change was
proven. When a test is needed:

- extend an existing test, or add a case to it, before writing a new one;
- test a behaviour at one layer, the cheapest one that shows the defect.

The last test for a distinct failure in one of these always stays, unless another enforced check shows
the same failure:

- a payroll amount, a rate, a limit or the date on which one changed;
- the public API, the format of the parameter files, and the wire contract where there is one (the sample API, the answers
  of the Angular project);
- a refusal: an input, a year or a parameter file that must not give an amount;
- process behaviour, cancellation and the release of resources;
- rare data that a consumer can receive, such as an unknown employee type or a month without a wage.

Keep a test that alone catches a product regression, whichever folder it lives in. Test a helper
directly only if it can silently give a wrong result, such as a gate that could pass without
checking anything, or has done so before. Otherwise the tests that use the helper fail when it
breaks.

Tests must not persist changes to user or machine environment variables, registry settings,
global tools or user certificates.

Test setup is designed, reviewed, and refactored like product code — never accumulated
as copy-paste arrange blocks. The canonical shape is a scenario, context, and builder,
sized to need:

- **Inline scenarios are the default for small, one-off variations.** The shared scenario
  mechanism owns assembly; the test supplies only what differs. A one-line variation does not earn a
  class and file. Here a payroll scenario is a valid request plus one change:

  ```csharp
  var request = Valid with { Months = [new MonthlyInput(MonthsOfYear.January, salary, workedDays, rndDays), .. Valid.Months.Skip(1)] };
  ```

- **Named scenario classes are promoted, not automatic.** A `sealed` scenario class earns
  one-concept/one-file status when at least one of these holds: the same arrangement is
  reused across test classes; setup is non-trivial (roughly more than five fluent
  statements, or an embedded fixture plus additional shaping); or the situation carries
  durable domain/landmark identity used across slices. `ReferenceScenario` and `LawExample` are promoted.
- **Domain-aware fluent builders.** Scenario state is expressed in domain verbs
  (`ForYear(...)`, `WithEmployeeType(...)`, `WithAgi(...)`), not raw file writes
  scattered through test bodies. Builders compose over the canonical filesystem fake and
  follow coding-style rules (sealed, no tuple returns, no concrete-collection parameters);
  where they live follows the test layout below.
- **Grow on demand.** The scenario mechanism, context, and builder are the pattern; named
  scenarios, test hosts, and builder vocabulary grow only when a promotion/reuse signal
  fires. No speculative infrastructure, and no infrastructure duplication either. Class
  promotion follows the rule above rather than file-count convention.

### Test layout

- A test mirrors its subject's source path with every `Internal` segment dropped, in the library's test project below
  `Unit/`: `Application/Validation/CapabilityPolicy.cs` is tested in
  `Unit/Application/Validation/CapabilityPolicyTests.cs`. Test namespaces follow test folders, so a test folder named
  like a BCL type shadows it there.
- A helper or fixture used by one slice lives in that slice's `Support/` or `Fixtures/`. Helpers and fixtures used by several slices stay in
  the test project's root `Support/` and `Fixtures/`. There is no separate test-support project.
- Tests whose subject is the whole calculation do not mirror a file. They live in `Reference/` (section 9), `Parity/`
  (the Angular project) and `Documentation/` (the examples of the README). The two public API tests stand in the root of the project,
  because their subject is the whole library.
- Where a test helper earns its own test (above), the mirror rule applies to it too. A subject with
  several test files keeps those files beside the subject.

## 2. Filesystem rule

**Testably supplies the repository's only filesystem double** through the shared
`System.IO.Abstractions.IFileSystem` contract (sealed decision; the independent TestableIO
analyzer enforces it wherever an abstractions assembly is referenced — even test code reaches `Path` through `IFileSystem.Path`):

- Unit and contract tests: `Testably.Abstractions.Testing.MockFileSystem`, assembled
  through the scenario builders.
- Tests that run a real process, and full-artifact smoke tests:
  `Testably.Abstractions.RealFileSystem`.
- Raw `System.IO` never appears in test code, and no second filesystem fake is ever
  introduced — one canonical fake per repository. Fault injection decorates that fake: an
  `IFileSystem` that delegates to the double and fails the chosen calls is
  the same fake with a failure, not a second one.
- Repository tooling and tests consume `IFileSystem` directly. The shipped library carries no
  filesystem-abstraction dependency: the file access it performs sits behind its own internal
  seam, `IParameterSource`. `FileParameterSource` is the only type that opens a file. A unit test hands
  the library its text with `SalaryParameters.FromJson`. Only a test that goes through the public door (`FromFiles`,
  `WithYearsFromFile`, `WithConstantsFromFile`) writes a real file, through `TemporaryFile`.

## 3. Test data policy — no inline dumps

**Raw JSON/XML/string-literal dumps pasted inline in test methods are forbidden.** A
test body states *intent*; the data it runs on lives in one of three sanctioned homes:

1. **Embedded fixture files** — in the `Fixtures/` folder of the slice that uses them, or the test
   project's root `Fixtures/` when several slices share them, loaded through a resource-loader helper by name. The default for file-shaped data:
   one small file per quirk, named for the construct it isolates, reviewable on its own.
2. **Typed builders** — for variation families where files would multiply: red tests
   composing a valid base plus exactly one offending construct through the builder. The
   variation reads as a domain statement in the test body, not as a diff between two
   pasted strings.
3. **Named constants** — small values. A value that one test class uses is a `private const` or
   `private static readonly` field of that class. A value that several files use, or a family of related
   values, lives in a static `<Domain>Data` class. A field in either place may hold a small JSON body:
   one top-level JSON value whose text sits on one source line within the 150-column limit. Nesting
   is allowed, as is composition from the class's own constants on that line; the declaration may
   wrap after `=`. A body spanning several source lines or a wider line goes through 1 or 2. A fragment
   that is not a complete JSON value stays only while something uses it.

A short literal is acceptable only when the literal *is* the subject under test (a
malformed file in a test of the reader). Structured data beyond the boundary in item 3
goes through 1 or 2.

Representative fixtures prove runtime behavior, not exhaustive coverage of the law. Do not
invent one hand-written payroll per branch and call that breadth: `EveryParameterHasAWitnessTests` checks
mechanically that each number of the parameter files on which an amount depends is covered, while a small corpus of sourced payrolls gives the
amounts. Documentation states the observed count rather than projecting completeness onto it.

## 4. Fakes and mocks

- **Substitute at seams only** (over interfaces). Records, value objects, and
  pure classes are constructed, never mocked. No mocking library is referenced: `IParameterSource` is the only
  seam, and the parameter files are a better fake than a mock.
- **Never hand-build types you do not own** where a published contract can be exercised
  instead: a parameter set is read by the library's own reader and changed with `with` or `ParameterJson`, not assembled in a test. This is the authorship side of
  the fakes-only-for-published-contracts posture (`quality-gates.md`).
- **No giant shared `TestBase`.** Shared behavior lives in scenario types and small
  single-responsibility helpers; a base class accumulating unrelated conveniences is
  split like any other class (`coding-style.md` §1 red flags apply to test code).
- **If mocking hurts, fix the seam, not the test.** A painful mock setup means the
  production boundary is wrong — redesign the seam instead of layering test helpers
  over it.

## 5. TUnit mechanics

- Naming: `{Symbol}_Should_{Expected_Behavior}[_When_{Condition}]`. Symbol names stay intact as one
  token (`TryResolve`, `NuGet`); every other word is underscore-separated and starts with a capital.
  Test classes are `{Sut}Tests`, one class per file; promote a SUT to a folder with per-area test
  files only when it outgrows comfortable navigation.
- TUnit creates a fresh instance per test: setup belongs in the constructor or
  `[Before(Test)]`; no state carried between tests, no shared mutable fields.
- Assertions state intent in the test body — snapshot testing is reserved for its two
  sealed uses (the public API surface lock, and the suppression
  ledger); behavior tests never snapshot. The one recording of our own amounts is `Regression/`, which says that an amount
  moved and is never evidence that it is right (section 9).
- The public API is locked by `Snapshots/PublicApi.verified.txt`. `PublicApiBaselineTests` shows a change as a diff of that file, and
  `ShippedAssetPublicApiTests` holds every asset of the package to it, each read from the build output, so build the solution
  first. After a deliberate change, read the received file and let it take the place of the verified one.
- Parallel keys and `[NotInParallel]` order tests inside one host only, while the hosts of one
  run — one per target framework — run at the same time.
- Parallel tests that start processes or compile carry a `[ParallelLimiter<…>]` of its own
  (`AngularParityParallelLimit`), because more of them at once only starve the hosts beside it.
- A test releases every thread, handle and process it starts, directly or through a process it launches.
- A measurement counts only what its subject causes. A whole-process count is never the measure: it moves with the
  runtime's own work, which the subject does not control. `AllocationTests` reads the bytes of its own thread and takes
  the smallest of ten measurements, because a collection that starts in between adds bytes that the calculation did not
  ask for.

## 6. The outside process is hermetic

The live comparison starts the Angular project under Bun. That process gets its input from the fixture and its code from
the pinned submodule. It inherits the environment of the test run, and nothing in it is read. No test, and no developer
running `dotnet test`, exports anything to make that true.

- **Fail fast, never skip.** A missing submodule, a missing install or a missing Bun is an instructive error that names the command to
  run, not a skipped test.
- **An owned process never outlives its fixture.** Teardown ends every process its test started and
  waits for each to be finished before it removes the folder the process used. Finished means the process has closed its
  handles.
- **A cleanup that can fail stands in a fixture, an `[After]` hook or a `using`,** not in `Dispose` or `DisposeAsync` of
  the test class: TUnit drops an exception from there without a word, and the run stays green.
- **The event decides a verdict, never the clock.** A test whose verdict rests on a product bound
  passing, or not passing, runs that bound on a manual `TimeProvider`, which moves only when the test
  moves it, and moves it only after the event the verdict rests on. A test that needs the bound running first waits for
  the timer to be created. Every other upper bound in a test is a hang guard: it decides no verdict, and only a
  hang reaches it.

## 7. Anti-patterns (never)

- Inline data dumps (§3).
- Real file I/O in a unit or contract test; raw `System.IO` anywhere in tests. A parameter file
  that the public door opens (§2) is the exception, because the file itself is the subject.
- Count assertions against the parameter files — a count describes one state of the law, and a
  count test turns every legitimate new year into noise.
- `Skip`. This document sanctions no skip mechanism; a missing prerequisite is an instructive
  failure (§6). A platform-gated leg is not a skip: it asserts the arm the platform can reach,
  names the branch it took, and both branches assert.
- Retrying, widening a bound for, or quarantining a flaky test. A flaky test is fixed at its root
  cause; a test is deleted only with evidence that its subject is gone, that another test proves
  the same thing, or that it protects nothing §1 names.
- A second filesystem fake, a resurrected retired helper, or infrastructure kept "just
  in case" — deleted code is recoverable from git.
- Testing library internals (System.Text.Json's conformance, TUnit itself, the BCL)
  — test our rules at our boundaries.

## 8. Mutation proofs

A change to a rule about permissions, security, data loss, writes to a user's machine, or about work
that never ends or ends with a wrong or incomplete result carries one mutation proof for each rule
that it changes. Other changes need none. A planted
fault that no test notices gets a test only when the behaviour is promised; otherwise one sentence in the pull request
says that it is not.

Invert or remove the rule in product code, show that a named test or other check fails for the
asserted reason, then restore it. A proof counts only when:

1. the slice is committed, or the mutated file holds no other uncommitted edit; the restore is by a
   saved copy or `git checkout HEAD --`, and the diff is byte-identical afterwards;
2. the mutated tree builds, and the record says whether it builds under the full analyzer build or
   only with `RunAnalyzers=false`. A mutant the full build rejects for a semantic diagnostic (dead
   code, a tautology, an unused member, a nullable error) is recorded as unreachable through that
   rule ID, not as a kill. A mutant rejected only for its spelling is re-spelled in an analyzer-clean
   form;
3. every binary the test exercises was rebuilt;
4. it fails on every target framework the rule ships on;
5. a test run that prints no total, or a total of 0, is not a result.

Mutation-tool scores are advisory. A tool that compiles mutants without the analyzer wall reports
kills that the real build would reject, so its results are replayed through the full build before
anyone relies on them.

## 9. Only in this repository

**An amount is right when the law says so, not when it equals our own output** (ADR-0001). An independent calculator is a
witness: it can support an amount, and it can be wrong too. Two
implementations that agree can both be wrong, and here they were. An amount that is not what the law says is a wrong
result in the sense of section 8.

| Layer | Question | Runs |
|---|---|---|
| Unit tests | Does the public API keep its rules? | always |
| Public API lock | Did a public type or member change, on any target? | always |
| Recorded Angular outputs | Does the library still match the Angular project? | always |
| Recorded amounts: `Regression/` | Did a change move any amount? | always |
| **Witnesses**: `Reference/` | Is the amount right? | always |
| Every parameter has a witness | Would somebody notice a wrong number? | always |
| Every combination | Does any mix of settings break what is true for every payroll? | always |
| Live Angular comparison | Does the library still match the Angular project that is checked out? | CI, and by hand |

**Existing tests are years of work.** Remove one only with the evidence that section 7 asks for, and name it in the pull
request. For more than a few at once, `slop-review.md` (Gardening) asks for two independent readers and a proof.

A **witness** is a calculation whose answer comes from the law or from somebody else's calculator, never from this library.

- `LawExamples.cs` is the answer key, rule by rule: worked examples of the communiqués, official tables, both sides of every
  date on which a rule changed, and payrolls that must be refused. **A new edge case is a new row here**, with its source.
- `calculator-references.tsv` and `rnd-references.tsv` are results of public calculators; the scenario type names the
  day on which they were read. **No test calls a website:** the calculator may change or disappear, the record does not.
- `EveryParameterHasAWitnessTests` changes every number of the two parameter files, one at a time, except the few on which
  no amount depends and which the test names. When no witness notices, it fails and names the number. It shows that a wrong number is noticed; that the present one is right follows from the
  witnesses. It also decides how many rows are enough: a row that adds no rule, no boundary and no number is one too
  many.
- `EveryCombinationTests` runs every year and type with a selection of families, disability, days and wage levels. It checks no amount, only
  promises: nothing is negative, no money comes from nowhere, the way back finds the same gross, a higher wage never pays less.
- `Regression/recorded-amounts.tsv` holds, for each year, type and direction, what the payrolls of `EveryCombinationTests` add
  up to and a digest of every amount in them. It is our own output, so it shows that an amount moved and never that it is
  right. A change that should move nothing leaves the file alone. When an amount should move, record again, read which groups
  moved, and give each kind of change a witness.
- `Parity/angular-outputs.jsonl` holds inputs and outputs of the Angular project. Only `AngularRecorder` writes it. Read
  the diff before you commit a new recording.
- A difference that the law explains is listed in the test, with the rule. A difference without a rule is a bug.

Test through the public door. The expected amount comes from the law, a public calculator or a computation that is written
out in the test; never paste our own output. Compare amounts to one kuruş; a public calculator that rounds
before it adds gets the tolerance that its scenario type names and explains.

`[Explicit]` marks the live comparison and its recorder, because they need Bun and the submodule, and the recorder of the
amounts: a plain `dotnet test` does not run them, and CI runs the comparison by name with a minimum number of tests.

### Commands

```bash
# Everything but the live comparison, on every framework that runs here (net472 on Windows only). The tests of the tools need
# Bun, the installed clone detector and the Release build, because the package is packed from it
dotnet test -c Release

# One class, or one test
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/RequestValidationTests/*"

# The live comparison: needs Bun and the submodule (git submodule update --init)
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/AngularParityTests/*"

# Record the Angular outputs again: after an update of external/maas-hesaplama, or for a new scenario
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/AngularRecorder/*"

# Record the amounts again, only when amounts should move
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/AmountRecorder/*"
```

### A new Angular scenario

Add it to `Parity/ParityScenarios.cs`: `CreateScenario` for twelve equal months, `CreateScenarioWithMonthlyArrays` for months
that differ. Then record. The Angular project knows only the years and rates it ships, so a scenario cannot test a rule
that it does not have; use the witnesses for that.

## 10. Left out, and why

| Rule of opencode-sdk-dotnet | Why not here |
|---|---|
| §1: secrets and the generator in the list of last tests | There are none. The amounts, the parameter files and the refusals stand there instead |
| §1: test files that several projects compile through links (`tests/Shared/`) | No source file is shared yet; the folder holds one build file |
| §3: generated record readers, bound-model corpus, transport and union tests | Nothing is generated, and the library has no transport |
| §5: emitter snapshots, the launcher's exit watches, handle census and sampling-gap detector, shared SDK compilations | They test the launcher and the generator |
| §6: isolation of the OpenCode server (environment map, scrubbed credentials, machine-wide configuration, run roots, model discovery, client locations, plugin tests, another build of the server) | No server. The rules that hold for any outside process stayed |
| §6: cleanup steps with a budget of their own, a wrapper's deadline above the bound it wraps | The one outside process ends by itself after each answer |
| §1: how a test isolates the home of the .NET CLI | No test touches it |
| §5: a lock between two test hosts, a pass of its own for heavy tests, blocking on a thread of its own | No test shares a resource between hosts, loads a machine for long, or blocks |
| §1: the test that caps the lines of test infrastructure | Not now: it is a few hundred lines. It comes when the infrastructure grows faster than the tests |

Guards in `tests/Turkish.HRSolutions.Tools.Tests/RepositoryGates` enforce a part of this page: assertions that can only say
"false", comparisons that ignore the order without saying so, the real clock, files over 800 lines, and folders that do not
mirror their subject. Each has a list of accepted sites; the lists are empty, and a pull request that adds a site gives the
reason.
