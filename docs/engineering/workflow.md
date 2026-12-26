# Repository Workflow

Date: 2026-12-26

Canonical working agreements for research, implementation, temporary work, verification, and Git
history.

This is the text of [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/workflow.md).
Only names and tools differ, and what has no counterpart here is left out; the last section lists it. "Only in this
repository" is our own.

## Collaboration

- Be direct, practical, and clear. Challenge decisions with mechanisms and sources rather than
  convention; do not agree your way into a weaker architecture.
- A question asks for an answer, not an unrequested mutation. When a request is ambiguous, present
  the options, recommend one, and ask.
- Read the canon and the code a change touches before writing. When the request leaves the structure
  open, take the shape the surrounding code already uses and name it in your summary. Prefer the
  smallest correct change over a broad refactor.
- When implementation contradicts current canon, stop the affected work and follow
  `deviation-protocol.md`; never silently code around the contradiction.

## Claims about the law

This rule covers every new claim about what the law asks, allows or does not have, in any words and in any text: a
design, a plan, an issue, a pull request, a review, a message. It does not cover the limits of .NET, of a
target framework or of this library.

What one text does not say, another often does. Check all of these places:

1. the law, in the version of the month in question, with its temporary articles (_geçici madde_);
2. the decrees and communiqués that carry it out, in the Official Gazette (_Resmî Gazete_);
3. the circulars and rulings of the Social Security Institution (SGK) and the Revenue Administration (GİB);
4. the worked examples and tables that those texts print;
5. public calculators: how they meet the same case;
6. a real calculation with this library: try it. If the other places gave nothing to try, say so.

Read the official text itself, not a summary of it.

Where the claim is first made, write the result of each place. Later text links to that record instead of
repeating it. Until every place is checked, write only where you looked, for example "not found in the
communiqué", and rest no decision on it.

## Repository artifacts and temporary work

All repository-authored artifacts are written in English.

Everything temporary - prototypes, scratch scripts, generated probes, and working notes - lives
under the fully gitignored root `.scratchpad/` directory. Nothing permanent references it. Give it a
minimal `Directory.Build.props` stub as an empty project that disables central package management, so
scratch projects do not inherit the repository's strict build infrastructure. Validated outcomes
move into code or canonical documentation.

The upstream submodule under `external/` is read-only evidence. Never hand-edit it.

## Verification

Verification requirements live in `quality-gates.md`, including the local check a change needs before
its pull request and the full gate CI runs on it. Run the local check, confirm the CI result before
claiming completion, and state honestly what was not run.

## Findings

A finding that the change at hand does not fix gets a record before the work moves on. Where the
record lives depends on who uses it:

- Work an outside person can act on or follow, and work scheduled for a release, is a public issue; scheduled work sits in
  its release's milestone.
- Other backlog is a line in `../ROADMAP.md`.

A declined finding gets one line with its reason in the pull request, and only when a later reader
would find the same thing again. A reading without a pull request puts that line where the reading
was asked for. Scratch notes, session messages, and review reports are evidence, not records.

## Dependency refresh

Versions live in `Directory.Packages.props`, the SDK in `global.json`, and repository tools in
`dotnet-tools.json`. A refresh takes the latest stable versions; a prerelease arrives only with the
work that needs it. It lands as one pull request with one commit per class, in this order, so a
class can be reverted alone, and the pull request passes the full completion gate:

1. **Servicing and shipped dependencies** — the SDK feature band and the runtime's servicing packages.
   The CHANGELOG names every raised dependency floor of the shipped package and the
   security fixes it carries.
2. **Tooling, playground and sandbox.**
3. **Analyzers** — every new diagnostic is decided per rule under the analyzer policy in
   `quality-gates.md`, never by a blanket suppression.
4. **Test stack** — last, so a test-host regression is the last commit; a snapshot format change
   is reviewed as a complete diff. Verify's open-source maintenance-fee exemption in
   `tests/Directory.Build.props` runs at most 12 months, and every refresh moves its end month.

## Documentation sessions

Research and decision sessions end with a documentation pass. Current canon or ADR updates when a
decision changes, and operational state in the roadmap, land here as one coherent commit when
the maintainer asks for it.

Documentation maintenance follows `documentation.md`, especially its lossless-relocation and
single-owner rules.

## Commits and CI

- Commit only when the maintainer asks for it or inside an explicitly agreed development loop where
  committing is part of the flow. A request to commit is that approval: commit without asking again.
- Use Conventional Commits: `feat`, `fix`, `perf`, `docs`, `test`, `refactor`, `build`, `ci`, or
  `chore`. Commits and pull request descriptions carry no AI-attribution trailers or footers
  (session links, co-author lines, "generated with" notes), even when a tool adds them by default.
- `perf` is distinct from `refactor` because performance work requires before/after benchmark
  evidence.
- A pull request opens once its change is reviewed and, where `quality-gates.md` asks for the
  local check, has passed it, so the CI the pull request triggers runs on finished work.
- Everything lands on `master` through a pull request, releases included: the changelog cut and
  the post-publish note are Markdown-only pull requests, on the maintainer's go for that release.
  `master` requires the `CI result` check, for administrators too.
- A pull request merges once the `CI result` check of its own head is green. After the merge, the work is done
  when the CI the merge commit triggers on
  `master` is green.
- CI runs on every pull request and on every push to `master`. Never put
  `[skip ci]` in a pull request's commits: the required check would not report, and the pull request
  could not merge.

## Only in this repository

**A payroll amount that looks wrong**

1. Write down the input and both amounts.
2. Compare with the law first, then with a public calculator. Name what you compared with. Call the amount
   wrong only after the checks in "Claims about the law".
3. Add the case to the tests, with the source.
4. Correct the parameters when a number changed, the formula when a rule was misunderstood.

**A new year.** [calculation.md](../architecture/calculation.md#a-new-year) lists what to look up and where.

**Dependencies.** The package that users install has as few dependencies as possible. A new one needs a reason in the pull
request. An advisory fails the build: update the package, do not silence it. An update of `external/maas-hesaplama` records
its outputs again ([testing.md](testing.md#commands)).

**Releases.** Only the maintainer starts `publish-nuget.yml`. It asks for the exact version and commit, and it
refuses a package without its license ([ADR-0009](../adr/0009-mit-license-with-attribution.md)).

## Left out, and why

| Rule of opencode-sdk-dotnet | Why not here |
|---|---|
| Claims about OpenCode | Its six places are those of the law here, one by one |
| Generated output, and the byte-identical generator checks of a refresh | Nothing is generated |
| The platform gaps read again at each refresh | There is no `#if` and no list of gaps; the first one starts it |
| The consumer leg run before a NuGet.org release | No server build to test against |
| The project board and its draft items | That board belongs to the opencode-dotnet organization. The roadmap page takes the place of its draft items |
| The private companion repository, the research log | There is neither |
| The merge queue | Deferred, by decision of the maintainer (26 December 2026) |
| CI that is chosen by the changed paths | Not now: every change gets the full run (`quality-gates.md`) |
| Polyfill | Not referenced yet; the rule arrives with the package |
