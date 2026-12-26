# Agent instructions

The entry point for every coding agent. It holds what applies before you know the task; the table below leads to the rest.

**A .NET developer can calculate a Turkish payroll to the kuruş, for any year the library supports, without knowing the
law, and can see where every amount comes from.** Every design, plan and brief starts from this sentence (`docs/VISION.md`).

## Rules

- An amount is right when the law says so. Our own output and the Angular project are evidence, not proof (ADR-0001).
  Compare with the law and with a public calculator before you call an amount wrong, and name your source.
- Money and rates are `decimal`. JSON is source-generated. The library works as native AOT.
- Results are immutable. The search for the gross wage allocates nothing (ADR-0008).
- Read the page for the task and the code around the change before you write. Take the shape that is there. Make the
  smallest change that is right.
- Do what was asked. No extra options, tests, documents or refactoring; name in one line what you think is missing.
- Keep the good code. "Less" is not the goal by itself, and tests are never removed in bulk
  (`docs/engineering/testing.md`).
- Correct what an analyzer or slopwatch reports; do not suppress it (`docs/engineering/quality-gates.md`).
- Never edit `external/`. It is the Angular original.
- Update the document that your change makes untrue, in the same pull request. No project document lives outside Git.
- Report what you ran and what you did not run.
- Commits and pull requests are in English and carry no attribution to an AI tool.
- Publish nothing. Only the maintainer releases a package (ADR-0009).

## Where to read

| Task | Read first |
|---|---|
| A wage, tax, premium or exemption; a new year; a rate that changed | `docs/architecture/calculation.md` |
| The public API, requests, results, warnings, capabilities, configuration | `docs/architecture/public-api.md` |
| A term of payroll, in Turkish or English | `GLOSSARY.md` |
| Writing or moving C# | `docs/engineering/coding-style.md` |
| Writing, changing or removing a test; an amount that looks wrong | `docs/engineering/testing.md` |
| Finishing a change; an analyzer, format, copy or AOT finding | `docs/engineering/quality-gates.md` |
| Making something faster or smaller | `docs/engineering/performance.md` |
| Reviewing a change | `docs/engineering/slop-review.md` |
| Branches, pull requests, dependencies, releases, a contradiction | `docs/engineering/workflow.md` |
| Writing a document | `docs/engineering/documentation.md` |
| Why something is as it is | `docs/adr/` |
| What to do next, what is known to be wrong | `docs/ROADMAP.md` |

The repository beats memory, plans and chat. When two documents disagree, stop and say so.
