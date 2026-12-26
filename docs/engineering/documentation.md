# Documentation

Date: 2026-12-26

Canonical rules for documentation ownership, authority, lifecycle, references, and lossless
maintenance.

This is the text of [opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet/blob/72178a459b0d0f749d11633bcba3330175e075e4/docs/engineering/documentation.md).
Only names differ, and what has no counterpart here is left out; the last section lists it. "Only in this repository" is
our own.

## Document roles

| Role | Homes | Meaning |
|---|---|---|
| Agent entry point | `AGENTS.md` | Universal operating rules and task-to-canon routing only |
| Vision | `docs/VISION.md` | What the product is, who it is for and when it is done; only the maintainer changes it |
| Current architecture | `docs/architecture/` | Normative current technical decisions, and how the law is read |
| Current engineering practice | `docs/engineering/` | Normative current authoring, quality, workflow, and documentation rules |
| Decision rationale | `docs/adr/` | Accepted decision context, trade-offs, consequences, and reversal triggers |
| Domain vocabulary | `GLOSSARY.md` | Current terms, Turkish and English, and explicitly avoided synonyms |
| Operational state | `docs/ROADMAP.md` | What is next, open, and known to be incomplete; shrinks as work lands |
| Consumer documentation | `README.md`, `CHANGELOG.md` | How to use the shipped package, complete on its own (Consumer documentation, below) |

Repository files and current canonical documents beat memory, dated research, transient plans, and
handoffs. If two current canonical sources appear to disagree, do not pick a winner silently; use
the deviation protocol.

## One canonical home

Every current fact has one canonical owner. Other appearances are short relays that link to the
owner instead of restating the full rule. Change-prone values are read from their mechanical source
instead of copied into prose.

Documentation refactors are lossless relocations, not summarization exercises. Preserve useful,
unique information in an appropriate canonical, rationale, evidence, or operational home. Delete a
passage only after proving it is an exact duplicate, obsolete without historical value, or retained
in a more authoritative source. Git history is not a substitute for accessible, useful canon.

Current-state documents describe the status quo rather than narrating their amendment history.
Dated evidence preserves the history and may state decisions later superseded; it must never be
used as current policy without following its links to current canon. ADRs record decision rationale,
not work-queue state.

## Dates and lifecycle

Every hand-written document under `docs/` carries a `Date:` line.

- In current-state and operational documents, `Date:` is the latest substantive update.
- In ADRs, `Date:` is the date of the decision represented by the current record; a material
  decision revision moves it, while an editorial link correction does not.
- Where a `Date:` records a historical snapshot rather than a current state, an editorial
  correction does not rewrite it.

A sentence that must change when a task completes belongs in `docs/ROADMAP.md` or a temporary
handoff, not in evergreen architecture or engineering canon. Keep affected documentation current in
the same change as code; documentation is not follow-up work.

## References

References point one way: documentation may cite code, but code artifacts never cite documentation.
Comments in source, project files, `.editorconfig`, workflows, and generated files explain the
status quo locally; they do not point to movable prose or narrate decision history.

Canonical documents — architecture, engineering, ADRs, and `GLOSSARY.md` — never point at
`docs/ROADMAP.md` content, which moves as work lands. Naming the ROADMAP as the home of operational state, as the
table above and `AGENTS.md` do, is routing, not a reference.

Audience decides placement. Knowledge for consumers of the package belongs in the consumer
documentation; knowledge shared by maintainers and agents belongs in architecture, engineering,
ADR, domain, or operational documents; guidance needed only by coding agents belongs in
`AGENTS.md`.

ADRs are created lazily under the criteria in `docs/adr/README.md`. Handovers are consumed against
live Git and GitHub, then deleted when the follow-up ships or a newer handoff supersedes them.

## Consumer documentation

`README.md` and `CHANGELOG.md` speak to people using the package.

- A change that alters what a consumer sees updates the README section that describes it,
  in the same pull request.
- Every `csharp` fence in `README.md` compiles in CI: `ReadmeExamplesTests` holds the same words as compiled code and
  runs them.
- `CHANGELOG.md` gets an entry under `[Unreleased]` for every user-facing change, in the same pull
  request. A released section is the delta from the previous published package: it states the
  status quo a consumer upgrading from that package meets, never the order of intermediate commits.
  A breaking change stands under `### 💥 Breaking changes`. A change of an amount names the rule of the law behind it.
- The README shows the project's status through BadgeSmith (`api.localstackfor.net`): one test-result badge per CI operating
  system, and one nuget.org badge. CI posts each operating system's test counts from `master` pushes through BadgeSmith's pinned
  `update-test-badge` action, and a failed post never fails CI; the workflow's comments own the mechanics. Each badge URL is
  checked live before it is committed.
- Consumer documentation names the law where its rule matters, but never sends a
  reader to the law, to another calculator or to the Angular project to learn how the library behaves; what a consumer
  needs is stated here.

## Only in this repository

- Every document is tracked in Git. A document that only one machine has does not exist.
- A statement about the law names its source: law and article, communiqué, or issue of the Official Gazette (_Resmî
  Gazete_).
- Documents and code are in English. Turkish terms stand beside the English ones in the glossary.
- Plans, reports and hand-overs do not belong here.
- The glossary holds no code. Finished work leaves the roadmap; `CHANGELOG.md` keeps it.

## Left out, and why

| Rule of opencode-sdk-dotnet | Why not here |
|---|---|
| Protocol provenance and `### 🔌 Protocol changes`, install instructions and pin mentions, curation rows | No protocol and no pin |
| The marker for a deliberate fragment of code | `ReadmeExamplesTests` compares every example and knows no exception |
| `docs/guide/` | The README is short enough to hold everything. A guide begins when it is not |
| The private companion repository and citations from it | There is none |
| The badge for GitHub Packages | Only trials of the publish workflow go there; users install from nuget.org |
