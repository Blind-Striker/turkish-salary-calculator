# Testing

Date: 2026-12-26

## What a test is for

A test protects a payroll amount, a rule of the public API, or a mistake that happened. If nobody can say what would break
unnoticed without it, do not write it.

- Extend a test or add a row before you write a new one.
- Prove every change; keep the proof as a test only when nothing else would catch the fault.
- **Existing tests are years of work.** Remove one only when the code it tests is gone or another test catches the same
  fault, and name both in the pull request. Never remove tests in bulk.

## The layers

| Layer | Question | Runs |
|---|---|---|
| Unit tests | Does the public API keep its rules? | always |
| Recorded Angular outputs | Did a change move an amount? | always |
| Public calculators and examples of the law | Is the amount right? | always |
| Live Angular comparison | Does the recording still match the Angular project? | CI, and by hand |

Two implementations that agree can both be wrong, and here they were. So an amount is right when the law or an
independent calculator confirms it, not when it equals our own output.

## Reference data

- `Parity/angular-outputs.jsonl` holds inputs and outputs of the Angular project. Only `AngularRecorder` writes it. Read
  the diff before you commit a new recording.
- `Reference/calculator-references.tsv` holds results that were read from public calculators, with the date in the code.
  The tests never call a website.
- A difference that the law explains is listed in the test, with the rule. A difference without a rule is a bug.

## Writing a test

- TUnit. Names say `Method_Should_Behaviour_When_Condition`.
- Test through the public door. An internal type gets its own test only when the public door cannot show the fault.
- The expected amount comes from the law, a public calculator or a computation that is written out in the test. Never
  paste our own output.
- Compare amounts to one kuruş.
- A new test is tried once against the broken code. A test that never failed proves nothing.

## Commands

```bash
# Everything that needs no other tool, on both frameworks
dotnet test

# One class, or one test
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/RequestValidationTests/*"

# The live comparison: needs Bun and the submodule (git submodule update --init)
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/AngularParityTests/*"

# Record the Angular outputs again: after an update of external/maas-hesaplama, or for a new scenario
dotnet run --project tests/Turkish.HRSolutions.SalaryCalculator.Tests -f net11.0 -- --treenode-filter "/*/*/AngularRecorder/*"
```

## A new Angular scenario

Add it to `Parity/ParityScenarios.cs`: `CreateScenario` for twelve equal months, `CreateScenarioWithMonthlyArrays` for months
that differ. Then record. The Angular project knows only the years and rates it ships, so a scenario cannot test a rule
that it does not have; use the reference data for that.
