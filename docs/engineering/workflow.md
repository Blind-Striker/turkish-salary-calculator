# Workflow

Date: 2026-12-26

## A change

1. Read the vision sentence and the page that `AGENTS.md` names for the task.
2. Work on a branch. One purpose for each pull request; stack them when one needs the other.
3. Run the check in [quality-gates.md](quality-gates.md).
4. An independent reviewer, a person or an agent that did not write the change, reads it. Correct what is found.
5. Merge when `CI result` is green.

Commits and pull requests are in English and say what changes and why. They carry no attribution to an AI tool.

## When something contradicts the documents

Stop that part of the work. Say what the document says, what you found, and what you propose. Do not code around it, and
do not reopen a decision for convenience. When the decision changes, its document changes in the same pull request.

## Findings

A finding that the change at hand does not fix gets a record before the work moves on: a public issue when an outside person can act on
it, otherwise a line in [the roadmap](../ROADMAP.md). A declined finding gets one line with its reason in the pull request, and only when
a later reader would find the same thing again. Scratch notes, session messages, and review reports are evidence, not records.

## A payroll amount that looks wrong

1. Write down the input and both amounts.
2. Compare with the law first, then with a public calculator. Name what you compared with.
3. Add the case to the tests, with the source.
4. Correct the parameters when a number changed, the formula when a rule was misunderstood.

## A new year

[calculation.md](../architecture/calculation.md#a-new-year) lists what to look up and where.

## Dependencies

- The package that users install has as few dependencies as possible. A new one needs a reason in the pull request.
- Versions stand in `Directory.Packages.props`. An advisory fails the build: update the package, do not silence it.
- An update of `external/maas-hesaplama` records its outputs again ([testing.md](testing.md#commands)).

## Releases

Only the maintainer starts `publish-nuget.yml`. It asks for the exact version and commit, and it needs a `LICENSE` file
([ADR-0009](../adr/0009-no-package-before-the-license.md)).
