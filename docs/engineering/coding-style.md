# Coding Style — hand-written code

Date: 2026-12-26

Binding authoring style for every hand-written line in this repository — product code,
`tools/`, and tests. Mechanical formatting is governed by `.editorconfig`. This document governs
what it cannot see: how code is decomposed, composed, and shaped.

Sections 1 to 6 are the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/coding-style.md).
Only names and tools differ, except in the layout of the library (§4); what is left out or decided differently stands in
section 8. Section 7 is our own.

## 1. The central rule

**Private methods are for local mechanics and narrative flow. Code that carries
behavior, policy, an algorithm, or a concept that deserves a name is extracted into a
named collaborator class.**

Private methods are right for:

- **Narrative helpers** — keeping a public method readable as a short story.
- **Local invariants** — internal state handling no other class needs.
- **Small technical details** — repeated mechanics with no domain meaning.

Red flags that demand extraction:

1. Private methods calling each other in chains — a workflow engine hiding in a class.
2. A private method containing a business rule, a policy, or a branching algorithm.
3. Five or more parameters — the parameter list is a class asking to exist.
4. Mutating three or more fields — temporal coupling.
5. The urge to unit-test a private method independently — extract it and test the class.
6. Generic, meaningless names on privates: `Process`, `Handle`, `Do`, `Execute`, `Run`.

Extraction targets by what the code *is*: a rule → `*Policy` / `*Validator`; an
algorithm → `*Classifier` / `*Calculator` / `*Normalizer`; a traversal → `*Walker` /
`*Projector`; an assembly job → `*Builder` / `*Composer`. Name the concept, not the
mechanism. A class is a unit of *meaning* with a testable contract — not a namespace
for a pile of static steps.

## 2. Interfaces, sealing, and dependency injection

- **Interfaces exist at seams**: filesystem, process, network, console, clock,
  environment, any external system, and cross-module boundaries — the places a test
  substitutes or a composition swaps. A seam's interface lives in the folder of the concept it belongs to, next to
  what it abstracts, never in a project-wide folder for interfaces.
- **Everything else is a `sealed class`.** Pure logic a test can construct directly
  gets no interface ceremony — no `IThing` for a single implementation nobody
  substitutes. The analyzer wall already enforces sealed-by-default (MA0053).
- **One exception: stateless policy is a `static class`.** A policy that is a pure function over
  the data it is given — no I/O, no collaborator, no mutable state — is a static class with static
  methods, because CA1822 and S2325 make a member that touches no instance state static, and an
  instance the type would never use earns nothing. The payroll formulas
  are the common case. The moment a policy needs a collaborator, I/O or state, it becomes a sealed
  class that receives its collaborators through its constructor: from the `ServiceCollection` in
  an executable, and by hand-written composition in the library's `SalaryCalculatorBuilder`. The library runs without a container; the one
  DI package it references holds only the interfaces that its registration methods need.
- **One home is static because the language puts it there:** extension-method
  containers. They hold declarations and thin forwarding only. A static class that performs I/O or takes a
  collaborator outside this home is a defect to fix, not a pattern to follow.
- **DI-first composition.** Every executable has exactly one composition root: a
  `ServiceCollection` that registers each collaborator behind its seam, handed to the
  CLI framework through its DI registrar. Commands and services receive dependencies
  through constructors — no service locators, no static mutable state, and no behavior on
  static classes beyond the stateless policies above. The executable's static composition-root factory is wiring only: it may
  construct/register concrete adapters but performs no I/O itself. A `playground/` or `sandbox/` app shows the shape a consumer writes, with the library calls in view: a console sample is exempt from this composition rule, and an app keeps its host's DI but need not extract policies for readability's sake. The shape:

  ```csharp
  public static class ToolApp
  {
      public static ServiceCollection CreateServices()
      {
          var services = new ServiceCollection();
          services.AddSingleton<IFileSystem, RealFileSystem>();
          services.AddSingleton<IAnsiConsole>(AnsiConsole.Console);
          services.AddSingleton<ToolLoggingOptions>();
          services.AddLogging(logging => logging.SetMinimumLevel(LogLevel.Trace));
          services.AddSingleton<ILoggerProvider, SpectreConsoleLoggerProvider>();
          services.AddSingleton<ILoggerProvider, FileLoggerProvider>();
          services.AddSingleton<IProcessRunner, CliWrapProcessRunner>();
          services.AddSingleton(TimeProvider.System);
          services.AddSingleton<CloneDetector>();
          services.AddSingleton<ICommandInterceptor, GlobalOptionsInterceptor>();
          return services;
      }

      public static async Task<int> RunAsync(string[] args, CancellationToken cancellationToken = default)
      {
          using var registrar = new DependencyInjectionRegistrar(CreateServices());
          var app = new CommandApp(registrar);
          app.Configure(config => config.AddCommand<VerifyClonesCommand>("verify-clones"));
          return await app.RunAsync(args, cancellationToken);
      }
  }
  ```

- **CLI composition is full-battery, not skeletal.** The single root owns configuration
  and mutable invocation options where needed, every external seam (`IFileSystem`,
  `IAnsiConsole`, process/network collaborators), Microsoft.Extensions.Logging providers,
  application services, and interceptors. Tool logging uses MEL end to end: structured
  `ILogger<T>` consumption, a Spectre-backed console provider, and an optional
  Testably-backed file provider configured by global log-level/log-file settings. Tests
  start from the same production registration path and replace seams after composition;
  they never reproduce the registration list in a parallel test-only root.
- **Cross-cutting CLI options ride an interceptor** (logging verbosity, global options), never
  copy-pasted per command. The composition root registers one exception handler for refusal output
  and exit mapping; commands do not catch refusals. The Tools library's interrupt type owns Ctrl+C
  subscription, and SIGTERM subscription on Linux and macOS; the file-based entry reaches it through
  `ToolApp.RunUntilInterruptedAsync`.
- **Statics never perform outside-world operations.** The composition root may instantiate
  and register adapters; actual filesystem, console, time, environment, process, and network
  work occurs only through injected seams. The TestableIO analyzer enforces the filesystem
  half mechanically.

## 3. Signature hygiene

- **No tuple returns** across class boundaries — a result worth returning is worth a
  named record. Tuples are tolerated only inside a method body.
- **No concrete collection parameters** (`List<T>`, `Dictionary<K,V>`) on non-private
  members — accept `IReadOnlyList<T>` / `IReadOnlyDictionary<K,V>` /
  `IEnumerable<T>` or a domain type. Collaborators that own mutable private
  state still return a snapshot or a read-only view appropriate to that ownership boundary.
- **A parameter cluster traveling together is a record asking to exist** — the same
  three values on four signatures means the domain grew a concept the code has not
  named yet.
- **Guard public inputs** with BCL throw-helpers; assert internal invariants with
  `Debug.Assert` - the repository's defensive-programming default
  (`quality-gates.md`).
- Immutability by default: records with `required`/`init`; name actual collection ownership
  rather than treating `IReadOnly*` as a deep-immutability guarantee. Hand-written domain types choose stronger ownership only
  when a concrete consumer or concurrency boundary requires it.
- **Regular expressions:** a regex whose pattern matches in linear time and whose input is
  repository-pinned or test-local passes `Timeout.Infinite` (`matchTimeoutMilliseconds:`), or
  `Regex.InfiniteMatchTimeout` where the API takes a `TimeSpan`. A regex over untrusted input, or
  one whose pattern can backtrack superlinearly, keeps a finite timeout with its reason beside it.
  The match timeout is wall-clock: on a linear pattern over pinned input it guards nothing and fails
  on a stalled runner.

## 4. Layout

- **Vertical feature slices as folders**, in every project except the library: a feature's types live together under its
  folder (`Benchmarks/`, `Clones/`), never in horizontal type-kind buckets spanning the project. Similar things sit
  together; a reader predicts where a type lives before opening the tree.
- **The shipped library is layered**: `Application/`, `Domain/`, `Infrastructure/` and `Common/`. Its second level keeps the
  folders it has (`Builders/`, `Requests/`, `Services/`, `Models/`, …); no new folder for a kind of type joins them. A type
  that one concept uses lives in that concept's folder, and `Common/` holds only what several layers share.
  `Internal/` holds a concept's implementation where its folder also has public types, and a file under any
  `Internal/` folder is internal.
- **In the library a folder is placement, and a namespace is API surface.** A public type declares
  `Turkish.HRSolutions.SalaryCalculator`, wherever its file stands, so moving it breaks no caller. An internal type declares the
  namespace of its folder. `NamespacePolicyTests` checks both in place of IDE0130.
- **A test project mirrors the layout of the project under test**: the folder path of a
  SUT predicts the folder path of its tests (`testing.md` owns the rule). In the library's test project the mirrored tree
  stands below `Unit/`.
- File = type (MA0048) is mechanical everywhere; folder = namespace (IDE0130) is
  mechanical in every project except for the exceptions in the arbitration section of `.editorconfig`.
  This document adds the *placement* discipline analyzers cannot see.
- **Split before it hurts:** a class approaching a few hundred lines, or a folder
  flattening into dozens of siblings, is a slice asking to be verticalized. Growth is
  handled by extraction and sub-foldering at the moment of pressure, not by a rewrite
  after the pain.

## 5. Simplicity, calibrated

Take from minimalist ecosystems the product discipline — small surface, few concepts,
no speculative abstraction. Do not take their function-soup idiom into C#: this
repository writes classicist .NET — classes and interfaces, DI, detailed tests against
seams. Both failure modes are named so neither wins:

- **Private-method soup**: one giant class, dozens of private/static steps, `List`
  parameters and tuple returns threading state through a hidden workflow — untestable
  except end-to-end. A known LLM-generation failure mode; review rejects it on sight.
- **Enterprise cosplay**: interfaces, factories, and layers wrapped around code with
  one caller and one shape. Extraction needs a *reason* from §1's red flags; a seam
  needs a *substitution* someone actually performs.

## 6. Enforcement

The analyzer wall already carries part of this document: MA0051 (method length), CA1501, CA1502
and CA1505 (inheritance depth, cyclomatic complexity, maintainability),
MA0048/IDE0130 (file/folder discipline), MA0053 (sealed), CA1062 (guards), the TestableIO analyzer
(I/O seam). No rule measures class length; review enforces what this document
states and the wall does not measure — and in agent-driven development, the executing
agent's plan carries these rules as constraints, so violations are defects, not style
preferences.

## 7. Only in this repository

**Formulas**

- A formula of the law is a pure static method: values in, value out, no state and no input or output.
- It is written in the order of the law, with the names of `GLOSSARY.md`, so that a payroll expert can read it. Do not
  reorder or simplify an expression while you move it: the last digits of a `decimal` depend on the order.
- Amounts and rates are `decimal`. `double` never touches money.
- Amounts are not rounded inside the calculation. The caller rounds for display.

**Speed and memory** ([ADR-0008](../adr/0008-allocate-only-the-result.md))

- On the path of the search: no LINQ, no closures, no collections, no boxing. `readonly struct` values passed by `in`.
- Elsewhere too, avoid needless work and allocation, and keep the code easy to read. Code that is harder to read for speed
  needs a benchmark that shows what it saves.
- C# 15 is used where it says something better. A `union` over value types boxes, so it stays off the search path.

**Errors and text**

- Wrong payroll input is a `Result` failure with a code; it never throws
  ([ADR-0003](../adr/0003-results-instead-of-exceptions.md)). A null argument is a mistake of the program and throws (§3).
- Requests and results own their lists, because a caller keeps them.
- JSON goes through a source-generated context, always.
- Numbers in messages use the invariant culture: on a Turkish machine `1.5` would print as `1,5`.
- Public members carry XML documentation that says what a payroll developer needs: the unit, the period, the law.

## 8. Left out, and why

| Rule of opencode-sdk-dotnet | Here |
|---|---|
| Generated output and wire models (introduction, §3) | Nothing is generated |
| Native interop holders as a static home (§2) | No native call |
| The SDK takes no DI dependency (§2) | One package with interfaces only, so that `AddSalaryCalculator` does not need a second package. The roadmap holds the split |
| The shipped library in vertical slices with `Models/` and `Abstractions/` groups, a root `Internal/` and `Hosting/` (§4) | The maintainer chose layers in February 2026. The flat public namespace and its test are here too, but internal types keep the namespace of their folder |
| DI extension methods in the namespace of Microsoft.Extensions.DependencyInjection (§4) | `AddSalaryCalculator` lives in the library's own namespace, so that one `using` finds everything |
