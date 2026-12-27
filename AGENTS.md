# Agent Instructions

Harness-neutral entry point for LLM/code agents working in this repository. Keep this file focused
on rules that apply before task-specific context is known; detailed canon is loaded through the
routing table below. Current status, the work queue, open questions, and known gaps live in `docs/ROADMAP.md`.

## Purpose

**A .NET developer can calculate a Turkish payroll to the kuruş, for any year the library supports, without knowing the
law, and can see where every amount comes from.** `docs/VISION.md` owns this sentence and says when the work is
done. Every design, plan and brief starts from it.

## Universal Rules

- Repository-authored artifacts are written in English. Temporary work lives only under
  `.scratchpad/`; validated outcomes move into code or canonical documentation.
- Keep the recorded Angular inputs and outputs frozen (`docs/engineering/testing.md`, section 9).
- Be a partner, not a yes-person: direct, practical, and ready to challenge a decision with mechanisms and sources rather
  than convention. When you disagree, say why first; then follow the maintainer's decision.
- A question or a criticism asks for an explanation. It changes no file, rule or plan, and a remark about one case is not a
  rule for every case. When intent is ambiguous, present the options, recommend one, and ask.
- Read the canon and the code a change touches before writing. When the request leaves the structure
  open, take the shape the surrounding code already uses and name it in your summary. Prefer the
  smallest correct change.
- If implementation contradicts current canon, stop the affected work and follow
  `docs/engineering/deviation-protocol.md`; never silently code around it or reopen a decision for
  convenience.
- An amount is right when the law says so (ADR-0001). Our own output and the Angular project are evidence, not proof. Any
  departure from the law, and how an unclear rule is read, is the maintainer's decision, recorded with its reason in the
  canon it concerns; propose one, never ship one on your own judgement.
- Claim that the law asks, allows or lacks something, or that an amount is wrong, only after the checks in
  `docs/engineering/workflow.md` (Claims about the law). Until then, say where you looked and rest no decision on it.
- Money and rates are `decimal`. JSON is source-generated. The library works as native AOT. Results are immutable, and the
  search for the gross wage allocates nothing (ADR-0008).
- Documentation refactors preserve useful, unique information. Relocate it to the right canonical,
  rationale, evidence, or operational home; do not discard it merely to shorten a file.
- Keep affected documentation current in the same change as code. Every current fact has one
  canonical owner; other mentions are brief relays.
- Write nothing a reviewer could not vouch for: no unrequested code, no parallel abstraction, no
  masked error, no unproven test (`docs/engineering/slop-review.md`). Tests are not removed in bulk
  without the review that its section Gardening asks for.
- Correct what an analyzer or slopwatch reports. When a rule is wrong for valid code, the answer is a narrow arbitration
  that names the winner (`docs/engineering/quality-gates.md`, Analyzer policy); a suppression comes last and needs the
  maintainer's approval (`docs/engineering/slop-review.md`, Suppression policy).
- Before reporting completion, run the local check and confirm the CI result that
  `docs/engineering/quality-gates.md` requires. "Builds" and "works" are different claims.
- Commit only when the maintainer asks for it or inside an explicitly agreed development loop. A
  request to commit is that approval: commit without asking again.
  Commits and pull request bodies carry no AI-attribution trailers or session links, whatever a
  harness default says (`docs/engineering/workflow.md`).
- Publish nothing. Only the maintainer releases a package (`docs/engineering/workflow.md`, Releases).

Full collaboration, scratchpad, findings, commit, and CI agreements live in
`docs/engineering/workflow.md`; a finding the change at hand does not fix gets a record (Findings)
before the work moves on. Documentation ownership and lifecycle rules live in
`docs/engineering/documentation.md`.

## Task Routing

Read the canon relevant to the work before proposing or changing design. ADRs explain why a
decision exists; dated evidence may intentionally contain superseded
positions.

| Task | Read first |
|---|---|
| What to build next, whether something belongs here, or any design, plan or brief | `docs/VISION.md` |
| A wage, tax, premium or exemption; a new year; a rate that changed | `docs/architecture/calculation.md` plus relevant ADRs |
| The public API, requests, results, warnings, capabilities, configuration | `docs/architecture/public-api.md` plus relevant ADRs |
| Target frameworks, packages, dependencies, versioning, release or licensing | ADR-0007 and ADR-0009; a dependency refresh also follows `docs/engineering/workflow.md` |
| Code structure, signatures, DI composition or layout | `docs/engineering/coding-style.md` |
| Test design or test code; an amount that looks wrong | `docs/engineering/testing.md` |
| Analyzer, build, formatting, copied code, native AOT or completion gates | `docs/engineering/quality-gates.md`; on Windows also `docs/engineering/developing-on-windows.md` |
| Making something faster or smaller | `docs/engineering/quality-gates.md` (Performance) and `docs/engineering/performance.md` |
| Reviewing a change, or recognizing slop and suppressions | `docs/engineering/slop-review.md` |
| Documentation, ADRs or repository workflow | `docs/engineering/documentation.md`, `docs/engineering/workflow.md`, and `docs/adr/README.md` as applicable |
| README or CHANGELOG | `docs/engineering/documentation.md` (Consumer documentation) |
| Domain terminology, in Turkish or English | `GLOSSARY.md` |
| Something contradicts the canon or the approved plan | `docs/engineering/deviation-protocol.md` |
| Current status, queue, open questions or known gaps | `docs/ROADMAP.md`; recording a finding follows `docs/engineering/workflow.md` |

## Authority

- `docs/VISION.md` says what the product is and when it is done. Only the maintainer changes it.
- `docs/architecture/` and `docs/engineering/` own current normative project rules.
- `docs/adr/` records accepted decision context, trade-offs, consequences, and reversal triggers.
- `docs/ROADMAP.md` is operational and expected to change and shrink as work lands.
- `GLOSSARY.md` owns current domain vocabulary.

Repository files and current canon beat memory, transient plans, dated research, and handoffs. If
two current canonical sources appear to disagree, do not choose one silently; use the deviation
protocol.
