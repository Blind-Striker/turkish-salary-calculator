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
setting is an optional property at the end of the record, a method on `SalaryCalculationBuilder<TBuilder>` and one on
`SalaryCalculationRequestBuilder`. A setting for one mode belongs to the builder of that mode, as `WithAgiIncludedInNet`.

- **Requests are immutable and unchecked** ([ADR-0006](../adr/0006-requests-do-not-check-themselves.md)).
- **A year always has twelve months, January to December in order.** A month without work has salary 0 or 0 days.
  `MonthlyInput.Uniform`, `FillForward` and `FillBackward` make them.
- **Identifiers are open values** ([ADR-0004](../adr/0004-identifiers-are-open-values.md)): `EmployeeTypeId.FromId(42)` is
  valid when the caller's own parameters define type 42.
- **The snapshot is immutable and not rounded.** Totals are stored. Averages and sums within a month are computed when read, so
  each has one definition. An average divides by the months with a salary.

## Errors and warnings

`Calculate` returns all errors at once and never throws for input
([ADR-0003](../adr/0003-results-instead-of-exceptions.md)). The rule for a new check: input that would give wrong amounts is
an error; a setting that has no effect is a warning.

| Code | Meaning |
|---|---|
| 1000 to 2999 | Wrong input |
| 3000 to 3999 | Warnings: a setting has no effect |
| 4000 to 4999 | The calculation found no answer |
| 5000 and up | Parameters are missing or unreadable |

Numbers are stable: a code is never used again for something else. The sample API maps them to HTTP 400, 422 and 500.

| Warning | When |
|---|---|
| `AgiNotApplicable` | AGI settings for 2022 or later, or for an employee type without AGI |
| `AgiIncludedInNetNotApplicable` | AGI in net outside net to gross, or where AGI does not apply |
| `EmployerDiscountNotApplicable` | The discount for a pensioner or for a type without it |
| `EducationExemptionNotApplicable` | An education for a type other than 5746 |
| `RnDDaysNotApplicable` | R&D days for a type without R&D |

## Capabilities

A form should not offer a setting that has no effect. `ISalaryCalculatorMetadata.GetCapabilities(year, type, pensioner, mode)`
answers from the same `CapabilityPolicy` that produces the warnings, so a form and a calculation cannot disagree. Switching
off the minimum wage exemption before 2022 is the one unavailable setting without a warning: the exemption is on by default,
so every old request would carry one.

## Parameters

`IYearParameterProvider` and `ICalculationConstantsProvider` answer lookups. The library has one class for each, embedded
or from a file; the embedded ones are shared and parsed once per process.

- Providers are checked when the calculator is created. Unusable parameters throw `SalaryCalculatorConfigurationException`
  with every reason. A missing value in a file, a repeated entry and periods that do not start with the latest are errors.
- `UseFileSystem` replaces both files. A custom provider replaces one side.
- With dependency injection the calculator gets the shorter lifetime of its two providers, so a scoped provider is never
  held by a singleton.
- A file is read once. A changed file needs a new calculator.
