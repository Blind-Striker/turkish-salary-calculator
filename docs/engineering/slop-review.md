# Slop Review

Date: 2026-12-26

What slop means in this repository, how to recognize it, and the rubric that every change and
every review applies. It complements `coding-style.md` and `testing.md`: they say how to
write code and tests, and this file says how to recognize text that should not have been written.

This is the text of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/slop-review.md),
with its IDs. Only names and tools differ; what is left out or decided differently stands in the last section.
"Only in this repository" is our own.

## Definition

**Slop** is code, a test, configuration or prose whose cost to verify and maintain exceeds the
value it adds. It compiles, passes the gate and looks plausible, yet it has at least one of these
properties:

- **removable:** deleting or simplifying it loses no behaviour and no information;
- **unrequested:** no stated purpose of the change needs it;
- **out of place:** it ignores an existing API, seam, convention or canon rule;
- **unproven:** no check would fail if it were wrong, or its author cannot explain it.

Every line that reaches `master` needs someone who can vouch for it.

Slop differs from technical debt. Debt is a deliberate, priced trade-off that announces itself
through friction. Slop is usually nobody's decision. It looks clean and green, and it grows with
volume and with parallel work that cannot see its own prior art. It is prevented at the gate and
swept continuously; it is not paid down later.

## Not slop here

These look like slop to a generic pass and are not:

- `ConfigureAwait(false)` in product code: the analyzer policy requires it.
- A one-implementation internal interface that tests substitute. It is a seam (`coding-style.md`
  §2), though R2 below still applies when it duplicates a BCL abstraction.
- A faithful port of the Angular project's behaviour that canon records (`../architecture/calculation.md`).
- An `#if` that an analyzer rule forces on one target framework.
- A suppression that follows the suppression policy below.

## Catalog

Each pattern has an ID that reviews and findings cite. Severity follows impact: **H** hides wrong
behaviour or makes a gate lie, **M** costs maintainability or consistency across slices, and **L**
is noise.

### Production code

| ID | Pattern | Sev |
|---|---|---|
| SLOP-01 | A parallel abstraction for a concern that an existing API, Polyfill or seam already covers | M |
| SLOP-02 | A near-duplicate helper or idiom in another slice | M |
| SLOP-03 | A speculative abstraction: an interface, factory or options type with no named reason | M |
| SLOP-04 | A one-call wrapper that adds no policy, or a half-applied abstraction | L–M |
| SLOP-05 | Misplaced defence: guards on internal invariants, missing guards at real boundaries | L / H |
| SLOP-06 | Error masking: catch and continue, catch and return a default, a comment-only catch | H |
| SLOP-07 | A silent fallback chain that turns a failure into a valid-looking result | H |
| SLOP-08 | A null-forgiving `!` with no stated guarantee | M |
| SLOP-09 | Comment slop: restating, history narration, plan residue, a stale rationale | L / M when stale |
| SLOP-10 | Dead code and leftovers from an abandoned approach | M |
| SLOP-11 | Scope creep: a drive-by rewrite, an unrequested option or feature | M |
| SLOP-12 | `CancellationToken.None` or `default` passed to get past a rule | M |
| SLOP-13 | Background work with no owner and no fault path | M–H |
| SLOP-14 | A policy literal repeated instead of one named constant | L–M |
| SLOP-15 | Private-method soup: stateful chains spread over many small members | M |
| SLOP-16 | Suppression sprawl: thresholds raised, one rule silenced through several channels | H |
| SLOP-17 | An unverified claim: a knob, flag, rule ID or number nobody checked | M–H |
| SLOP-18 | Generic naming and boolean parameters that hide intent | L |
| SLOP-19 | Reinventing what the BCL or Polyfill already provides | L–M |
| SLOP-20 | Async elision applied inconsistently | L |
| SLOP-21 | A target-framework or OS `#if` that duplicates a platform helper | M |
| SLOP-22 | A process, handle or disposable with no named owner | H |
| SLOP-23 | Suppression rot: an exemption that no longer suppresses anything, or whose reason is false | M |

### Tests

| ID | Pattern | Sev |
|---|---|---|
| SLOP-T01 | An expected value taken from running our own implementation | H |
| SLOP-T02 | A test weakened or edited to go green, or production code special-cased for a test | H |
| SLOP-T03 | A hollow or boolean-collapsed assertion, or a branch whose defect no check would catch | M–H |
| SLOP-T04 | Copy-pasted arrange instead of a builder | M |
| SLOP-T05 | Redundant tests and oversized test classes | M |
| SLOP-T06 | Asserting implementation detail instead of the contract | L–M |
| SLOP-T07 | A verdict decided by the clock | M–H |
| SLOP-T08 | A test for a case the public contract or a parameter file cannot produce | L |
| SLOP-T09 | Snapshot auto-accept | H |
| SLOP-T10 | A test of a test helper that could not silently give a wrong result | M |

### Prose and configuration

| ID | Pattern | Sev |
|---|---|---|
| SLOP-P01 | A copied canon rule that drifts from its owner | M |
| SLOP-P02 | Configuration appended instead of merged: duplicate globs, repeated reasons | L |
| SLOP-P03 | Filler in commits, pull requests and ADRs | L |
| SLOP-P04 | An XML summary that only restates the member name | L |
| SLOP-P05 | Mechanism narrated in a public `<summary>`, where it reads as contract | M |

## Rubric

Apply the rubric per file or per slice, after the gate is green. Do not flag what the gate already
catches. Each item is pass, fail or not applicable, and a fail names its reason.

### Production code

- **R1. It earns its place.** Deleting or simplifying the construct would lose behaviour or
  information. A wrapper exists because it adds policy, such as error mapping that callers rely on.
- **R2. One abstraction per concern.** Look in the BCL, Polyfill and the existing seams first. A
  substituted seam that duplicates `TimeProvider`, for example, fails this item even though it
  passes R3.
- **R3. Every interface names its reason:** a seam that tests substitute, a public extension
  point, or DI composition.
- **R4. Guard at boundaries, trust nullable annotations inside.** Public entry points guard their
  arguments. Internal code does not re-check what the annotations prove.
- **R5. No masked errors.** A catch rethrows, filters, or converts the error into a typed outcome
  the caller sees. It never returns a default. A best-effort swallow follows the suppression policy
  below.
- **R6. No silent fallback.** A degraded path is visible to the caller or in the result.
- **R7. Every `!` states its guarantee** in one sentence, or it goes.
- **R8. Cancellation flows.** `CancellationToken.None` appears only with a stated reason, for
  example a shutdown that must finish after the caller cancelled.
- **R9. Comments say why, in the present tense.** No restating, no plan numbers, no history, no
  documentation paths (`documentation.md`). A rationale stays true for the code beside
  it.
- **R10. One source per policy constant,** including values that the law or the Angular project fixes.
- **R11. Scope.** Every hunk traces to the stated purpose of the change.
- **R12. Suppressions follow the policy below.**
- **R13. Background work has an owner and a fault path.** A task that is started and not awaited
  is either stored and observed by its owner, or its comment states what owns it and where its
  faults go, and the code backs that claim.
- **R14. A multi-target fork earns its place.** Each `#if` names the API gap that Polyfill and the
  platform helpers do not cover, or the analyzer rule that forces it. A gap that stays open has its
  row in ADR-0007, with what was tried.
- **R15. Every process, handle and disposable has a named owner.** No disposable is captured by a
  discarded task.

### Tests

- **T1. The oracle comes from outside evidence:** the law, an official table or example, or the answer of a
  public calculator kept as test data. It is never pasted from our own output.
- **T2. The test fails if the change is reverted.** A fix shows red, then green. Characterization
  tests that pin behaviour a rewrite keeps are proven by a named mutant instead of T2's
  red-then-green.
- **T3. Assertions state intent and print a useful failure.** A collection assertion reports the
  elements it saw; `Assert.That(x.Any(…)).IsTrue()` reports only `false`.
- **T4. Arrange goes through builders.**
- **T5. Existing assertions are not weakened** in a fix without a recorded decision and the
  evidence from the law that the old expectation was wrong.
- **T6. Assert the contract,** not implementation detail.
- **T7. The event decides, never the clock** (`testing.md` §6). A verdict never rests on a duration.
- **T8. The case is reachable** through the public contract or a parameter file.
- **T9. Tests of string-shaping code cover the boundaries:** separators at both ends, and escape
  characters next to quotes.
- **T10. It earns its place.** Deleting the test would let a named defect through unnoticed
  (`testing.md` §1).

### Prose and configuration

- **P1.** One canonical home, with relays elsewhere. No duplicated globs or conditions, and one
  shared reason instead of copies.
- **P2.** A `<summary>` says what the member is for, in more than its name, in about 40 words or
  fewer. Mechanism detail goes in `<remarks>`.
- **P3.** A new claim about the law gives or links the result of each check (`workflow.md`, Claims about the law).

## Suppression policy

A suppression silences a gate, so it is rare, visible and counted:

- **It names the rule and its reason,** and the reason is true for the code beside it.
- **It has the maintainer's approval.** A new suppression is called out in the pull request body.
- **One channel per rule per file.** The channels are:
  - `[SlopwatchSuppress]` and `slopwatch-ignore`;
  - `#pragma warning disable`;
  - `[SuppressMessage]`;
  - `.editorconfig` severities, `.globalconfig` and `<NoWarn>`.
- **It is counted.** Today no code file and no project file holds one, and slopwatch fails on the first, so its baseline
  (`.slopwatch/baseline.json`) moves in the same pull request as the suppression. The arbitrations in `.editorconfig` and
  `.globalconfig` are counted by the reviewer.
- **A best-effort swallow** is a failure the caller cannot act on, such as cleanup after the
  outcome is already decided. It uses a reason-bearing `[SlopwatchSuppress("SW003", "...")]` that
  says where the failure is observed. A discarded `Try…` result is not a substitute.
- **A suppression that no longer suppresses anything is removed,** and so is one whose reason is
  no longer true.

The preferred order is the code fix, then a narrow per-rule arbitration that names the winning rule
(`quality-gates.md`, Analyzer policy), then a suppression.

## How review uses this

- A review of a design, a plan or a feature first compares it with `../VISION.md`: which payroll question
  it serves, and what it leaves out without saying so.
- Every review also answers "what can be deleted?". A finding that asks for one more guard or test
  names the realistic failure it prevents.
- A reviewer judges independently before reading the pull request description, cites catalog IDs
  and rubric items, and flags only what is above a confidence bar.
- A reviewer from a different model family than the author's reviews every change that a model
  drafted.
- Every finding the change does not fix gets a record (`workflow.md`, Findings).

## Gardening

After a wave of work, one pass over the commits, reverts and review findings:

1. A mistake that happened twice is a class. Fix the class, not the instance.
2. Take the highest level that works: remove the second way of doing it, then a type or analyzer,
   then a guard whose message names the fix, then a test of behaviour. Prose comes last, and only
   for a judgement call, because nothing fails when a contributor skips it.
3. Show that a new guard fails on the real mistake.
4. Delete the prose that a guard now enforces.
5. When a kind of slop keeps coming back, find the instruction that asks for it (a template, a brief,
   a rule here) and fix that too. Deletion alone does not last.

After every release, prune the tests once. Count the tests and lines added since the last release,
find out why they were added, and delete those that protect nothing `testing.md` §1 names.

Before tests are deleted in bulk, two independent readers judge each one, agents from two different
model families. Only a test that both would delete is a candidate. If it covers something that §1
protects, break that with all the proposed deletions applied: when no other check fails, the test
stays.

## Only in this repository

- **Slop is not everything that is long.** The formulas are long because the law is, and a table of reference results is worth its
  lines. A review that guts the project has failed as much as one that lets slop in.
- **Two paths through the same formula prove nothing about the amount.** Presented as proof they are SLOP-T01.

## Left out, and why

| Rule of opencode-sdk-dotnet | Here |
|---|---|
| SLOP-G1 to G5, and generated output under "Not slop here" | Nothing is generated |
| Claims about OpenCode (P3) | Claims about the law, with the same demand |
| The wire format as a way to reach a case (T8, SLOP-T08) | Nothing goes over a wire; the parameter file stands in its place |
| The suppression ledger, a test that fails on every added, removed or changed suppression | Not here yet: a reviewer has to see a changed arbitration until it is |
| The research behind the catalog | It is a private document of that repository |
