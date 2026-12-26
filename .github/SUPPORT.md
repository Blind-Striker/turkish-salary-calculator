# Support

## Getting help

### Questions about using the library

Read [the README](../README.md) first. It covers every kind of calculation, dependency injection, errors, warnings and own
parameter files. If it does not answer your question:

Ask in the [Q&A category of Discussions](https://github.com/Blind-Striker/turkish-salary-calculator/discussions/categories/q-a); usage questions are answered there.

### Wrong amounts, bugs and ideas

Blank issues are disabled. Use the form that fits:

- the [wrong-amount form](https://github.com/Blind-Striker/turkish-salary-calculator/issues/new?template=wrong_amount.yml),
  when the library gives an amount that you do not expect;
- the [bug form](https://github.com/Blind-Striker/turkish-salary-calculator/issues/new?template=bug_report.yml),
  when the library behaves differently than documented in any other way;
- the [feature-idea form](https://github.com/Blind-Striker/turkish-salary-calculator/issues/new?template=feature_idea.yml),
  for an idea that would make the library more useful.

Before you file one:

1. Search the [existing issues](https://github.com/Blind-Striker/turkish-salary-calculator/issues).
2. Read the known gaps in [the roadmap](../docs/ROADMAP.md#known-gaps).
3. For an amount, check the month: many rates changed in the middle of a year.
4. Please try the latest version and tell us whether it still happens.

Remove names, identity numbers and everything else that identifies a person from a payslip before you attach it.

### The law itself

The library calculates; it does not advise. For the question whether an incentive applies to your company, ask your
accountant, the Social Security Institution (SGK) or the Revenue Administration (GİB).

### Security issues

Never report a vulnerability in a public issue. Follow the private reporting instructions in
[SECURITY.md](SECURITY.md), which has its own response timeline.

## Support policy

**Package versions.** Only the latest release on NuGet.org is supported; until the first one, it is `master`.

**.NET versions.** Support covers the runtimes the package targets: .NET 10, .NET 11, and .NET
Framework 4.7.2 or later. A project on another runtime, such as .NET 8, can install the
`netstandard2.0` asset, but that runtime is not tested or supported.

**Years.** The library calculates the years that the README names. A new year is added when its official numbers are
published, not before.

**Response time.** Response time is not guaranteed.
