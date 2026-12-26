# The public API

Date: 2026-12-26

What a user of the library sees, and the rules behind it. The [README](../../README.md) shows how to use it.

## Two doors, one contract

```text
UseGrossToNet / UseNetToGross / UseTotalToGross ─┐
SalaryCalculationRequest.For(year)… ─────────────┼─► SalaryCalculationRequest ─► ISalaryCalculator.Calculate ─► Result<YearlySalarySnapshot>
new SalaryCalculationRequest(…) ─────────────────┘
```

The request record is the contract, builders only fill it ([ADR-0002](../adr/0002-the-request-is-the-contract.md)). A new
setting is an optional `init` property of the record, a method on `SalaryCalculationBuilder<TBuilder>` and one on
`SalaryCalculationRequestBuilder`. A setting for one mode belongs to the builder of that mode, as `WithAgiIncludedInNet`.

- **Requests are immutable and unchecked.** A request copies its months, so a later change to the array does not reach it ([ADR-0006](../adr/0006-requests-do-not-check-themselves.md)).
- **A year always has twelve months, January to December in order.** A month without work has salary 0 or 0 days.
  `MonthlyInput.Uniform`, `FillForward` and `FillBackward` make them. `FillForward` insists on January, because a guess for
  the months before would change the cumulative tax base: a person hired in March starts with zero, not with the minimum wage.
- **Identifiers are open values** ([ADR-0004](../adr/0004-identifiers-are-open-values.md)): `EmployeeTypeId.FromId(42)` is
  valid when the caller's own parameters define type 42.
- **The snapshot is immutable and not rounded.** Totals are stored. Averages and sums within a month are computed when read, so
  each has one definition. An average divides by the months with a salary. The half-year totals and averages are there for the
  half-yearly cost reports of TÜBİTAK projects.

## Errors and warnings

`Calculate` returns all errors at once and never throws for input
([ADR-0003](../adr/0003-results-instead-of-exceptions.md)). The rule for a new check: input that would give wrong amounts is
an error; a setting that has no effect is a warning.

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
answers from the same `CapabilityPolicy` that produces the warnings, so a form and a calculation cannot disagree. One
exception: the switch for the minimum wage exemption is "unavailable" before 2022, as in the original form, but it still
decides the income tax incentive of 17103 and 27103 in those years. There is no warning about it.

## Parameters

`IYearParameterProvider` and `ICalculationConstantsProvider` answer lookups. The library has one class for each, embedded
or from a file; the embedded ones are shared and parsed once per process.

- Providers are checked when the calculator is created. A file that cannot be used, a provider without years or without one of
  the ten employee types throws `SalaryCalculatorConfigurationException` with every reason in `Errors`. So does a number that
  cannot be right, for example a rate of 14 instead of 0.14: `ParameterValidator` holds the rules. In a file, a missing value,
  an unknown name and a name that stands twice are errors too.
- `formatVersion` is the version of the file format. A file with another version is refused and not guessed at.
- `UseFileSystem` replaces both files. A custom provider replaces one side. With dependency injection, name the other side
  first: `UseEmbeddedResources()`, then the custom provider.
- With dependency injection the calculator gets the shorter lifetime of its two providers, so a scoped provider is never
  held by a singleton.
- A file is read once. A changed file needs a new calculator.
