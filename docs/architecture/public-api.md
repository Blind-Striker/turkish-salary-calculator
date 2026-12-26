# The public API

Date: 2026-12-26

What a user of the library sees, and the rules behind it. The [README](../../README.md) shows how to use it.

## Two doors, one contract

```text
UseGrossToNet() / UseNetToGross() / UseTotalToGross() ─┐
SalaryCalculationRequest.For(year, mode)… ─────────────┼─► SalaryCalculationRequest ─► ISalaryCalculator.Calculate ─► Result<YearlySalarySnapshot>
new SalaryCalculationRequest(…) ───────────────────────┘
```

The request record is the contract, builders only fill it ([ADR-0002](../adr/0002-the-request-is-the-contract.md)). A new
setting is an optional `init` property of the record, a property of the internal `CalculationSettings`, a method on
`Calculation<TDirection>` and one on `SalaryCalculationRequestBuilder`. A setting for one direction is an extension method for that
direction, as `WithAgiIncludedInNet`.

- **The direction comes first, then the year.** An entry point returns a `YearStep<TDirection>` that offers only `ForYear`, so the
  compiler refuses a calculation without a year. `SalaryCalculationRequest.For` asks for both at once.
- **Everything that starts or continues a calculation is a method,** also the entry points, so that C# 7.3 and Visual Basic can call
  it.
- **A fluent step is a new value.** `Calculation<TDirection>` and `SalaryCalculationRequestBuilder` are immutable structs and allocate
  nothing. Setting something twice
  replaces it as a whole. Every step carries `[Pure]`, so that an analyzer can warn about a step whose result nobody uses.
- **Requests are immutable and unchecked.** A request copies its months, so a later change to the array does not reach it ([ADR-0006](../adr/0006-requests-do-not-check-themselves.md)).
- **A year always has twelve months, January to December in order.** A month without work has salary 0 or 0 days.
  `MonthPlan`, `MonthlyInput.Uniform`, `FillForward` and `FillBackward` make them. In a plan `Only` wins over `From`, and nothing is
  reduced in silence: more R&D days than worked days are an error. `FillForward` insists on January, because a guess for
  the months before would change the cumulative tax base: a person hired in March starts with zero, not with the minimum wage.
- **Identifiers are open values** ([ADR-0004](../adr/0004-identifiers-are-open-values.md)): `EmployeeTypeId.FromId(42)` is
  valid when the caller's own parameters define type 42.
- **The snapshot is immutable and not rounded.** Totals are stored. Averages and sums within a month are computed when read, so
  each has one definition. An average divides by the months with a salary. The half-year totals and averages are there for the
  half-yearly cost reports of TÜBİTAK projects. `snapshot[MonthsOfYear.March]` is a month by its name.

## One namespace

Every public type declares `Turkish.HRSolutions.SalaryCalculator`, also `AddSalaryCalculator`, so one `using` finds the whole
library. Internal types keep the namespace of their folder. `NamespacePolicyTests` checks both.

## Errors and warnings

`Calculate` returns all errors at once and never throws for input
([ADR-0003](../adr/0003-results-instead-of-exceptions.md)). Months that could not be made give their own errors in
place of the check of the months. Only a `default` value of `Calculation<TDirection>`, which has no calculator, throws. The rule for
a new check: input that would give wrong amounts is an error; a setting that has no effect is a warning.

| Code | Meaning |
|---|---|
| 1000 to 2999 | Wrong input |
| 3000 to 3999 | Warnings: a setting has no effect |
| 4000 to 4999 | The calculation found no answer |
| 5000 to 6005 | Parameters are missing, unreadable or cannot be right |
| 6999 | An unexpected fault, for example an amount that is too large for a `decimal` |

Numbers are stable: a code is never used again for something else. The sample API maps them to HTTP 400, 422 and 500.

| Warning | When |
|---|---|
| `AgiNotApplicable` | AGI settings for 2022 or later, or for an employee type without AGI |
| `AgiIncludedInNetNotApplicable` | AGI in net outside net to gross, or where AGI does not apply |
| `IncentiveNotApplicable` | 6111, 17103 or 27103 for a working pensioner |
| `EmployerDiscountNotApplicable` | The discount for a pensioner or for a type without it |
| `EducationExemptionNotApplicable` | An education for a type other than 5746 |
| `RnDDaysNotApplicable` | R&D days for a type without R&D |

## Capabilities

A form should not offer a setting that has no effect. `ISalaryCalculatorMetadata.GetCapabilities(year, type, pensioner, mode)`
answers from the same `CapabilityPolicy` that produces the warnings, so a form and a calculation cannot disagree. The switch for the
minimum wage exemption is available before 2022 only for 17103 and 27103, whose tax support it decides then; the original form does not
offer it there. Switching it off where it has no effect gives no warning.

## Parameters

`SalaryParameters` holds the wages, brackets and rates of one calculator. It is immutable and checked when it is made
([ADR-0010](../adr/0010-one-validated-snapshot-of-parameters.md)).

| Source | For |
|---|---|
| `Embedded` | The parameters of the library, read once per process and shared |
| `Embedded.WithYears`, `WithYearsFromFile` | Years to add or correct; every other year stays |
| `WithConstants`, `WithConstantsFromFile` | Other rates or types for the same years. A change in July is one more period, first in the list |
| `FromFiles`, `FromJson`, `FromData` | Everything of your own: two files, two texts, or objects from a database |

- **One check for every source.** `ParameterValidator` holds the rules. Unusable data throws `SalaryCalculatorConfigurationException`
  with every fault in `Errors`; a fault names its place, the rule and the value. `WithYears` checks the new years only.
- **A file says its format.** `formatVersion` is 1. Another version is refused and not guessed at, and so are an unknown name, a name
  that stands twice and a missing value.
- **A file is read once.** A changed file needs new parameters and a new calculator.
- **With dependency injection,** parameters, calculator and metadata live equally long, so a scoped source is never held by a
  singleton. The last `AddSalaryCalculator` replaces the ones before.
- **`Revision` names the data:** the version of the library, or a hash of the data in the format of the files. Nobody pays for the
  hash before it is read. `YearlySalarySnapshot.ParameterRevision` passes it on, so a stored payroll can be traced to its data.
- `ISalaryCalculator.Parameters` shows what a calculator uses.
