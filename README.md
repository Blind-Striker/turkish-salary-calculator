# Turkish Salary Calculator for .NET

[![NuGet](https://img.shields.io/endpoint?url=https%3A%2F%2Fapi.localstackfor.net%2Fbadges%2Fpackages%2Fnuget%2FTurkish.HRSolutions.SalaryCalculator)](https://www.nuget.org/packages/Turkish.HRSolutions.SalaryCalculator) [![CI](https://github.com/Blind-Striker/turkish-salary-calculator/actions/workflows/ci.yml/badge.svg)](https://github.com/Blind-Striker/turkish-salary-calculator/actions/workflows/ci.yml) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/LICENSE)

Calculates a Turkish payroll (_bordro_) for a whole year: gross to net (_brütten nete_), net to gross (_netten brüte_) and
total employer cost to gross. It covers 2016 to 2026 and knows premiums, income tax, stamp tax, the minimum wage exemption,
the minimum living allowance (_AGI_), disability, pensioners and the R&D incentives.

- **.NET 10, .NET 11 and .NET Framework 4.7.2** or later, with native AOT on .NET 10 and 11. No dependency on .NET 11 and one on
  .NET 10, `Microsoft.Extensions.DependencyInjection.Abstractions`. [Older versions](#older-net-and-older-compilers) work too.
- **Checked** against the law, six public calculators and the project it was ported from.
- **Small.** A year allocates about 6 KB, in every mode.

```bash
dotnet add package Turkish.HRSolutions.SalaryCalculator
```

## First calculation

```csharp
using Turkish.HRSolutions.SalaryCalculator;

var calculator = SalaryCalculatorBuilder.Create();
var result = calculator.UseGrossToNet().ForYear(2026).Calculate(60_000m);

var january = result.Value[MonthsOfYear.January];
var december = result.Value[MonthsOfYear.December];
```

The same gross wage gives another net wage later in the year, because the income tax brackets apply to the sum since January:

| 60,000 TRY gross, 2026 | January | December |
|---|---:|---:|
| SGK premium and unemployment insurance | 9,000.00 | 9,000.00 |
| Income tax before the exemption | 7,650.00 | 13,770.00 |
| Exempt income tax | 4,211.33 | 5,615.10 |
| Stamp tax after the exemption | 204.70 | 204.70 |
| **Net wage** | **47,356.62** | **42,640.40** |

Create the calculator once and share it. It is thread-safe and keeps no state between calculations.

The examples below continue with this `calculator`. They need no other `using`: every type of the library is in this one namespace.

## The other two directions

```csharp
var netToGross = calculator.UseNetToGross().ForYear(2026).Calculate(50_000m);
var costToGross = calculator.UseTotalToGross().ForYear(2026).Calculate(100_000m);
```

A net of 50,000 TRY needs 63,697.50 TRY gross in January. A budget of 100,000 TRY pays for 80,808.08 TRY gross.

The gross and the net wage that you enter belong to a full month of 30 days. The total cost belongs to the days that were
worked.

**Nobody is paid less than the minimum wage.** In all three directions a lower amount is raised to it, without a warning: a budget of
10,000 TRY a month in 2026 costs 40,874.63 TRY. Compare `CalculatedGrossSalary`, `FinalNetSalary` or `EmployerTotalCost` of the month
with what you entered.

## Months that differ

A `MonthPlan` starts with twelve equal months and changes some of them. `From` holds until December or the next `From`, and
`Only` is for one month:

```csharp
var plan = MonthPlan.All(60_000m)
    .From(MonthsOfYear.July, 75_000m)
    .Only(MonthsOfYear.March, workedDays: 20);

var planned = calculator.UseGrossToNet().ForYear(2026).Calculate(plan);
```

What you do not name keeps its value. `Only` wins over `From`, whichever comes first. When the same method sets the same
thing for the same month twice, the last call counts. A person hired in March starts with zero:
`MonthPlan.All(0m).From(MonthsOfYear.March, 60_000m)`.

`FillForward` does the same for a list of months and salaries. It holds a value until the next entry:

```csharp
var raise = MonthlyInput.FillForward(
    (MonthsOfYear.January, 60_000m),
    (MonthsOfYear.July, 75_000m));

var hiredInMarch = MonthlyInput.FillForward(
    (MonthsOfYear.January, 0m),
    (MonthsOfYear.March, 60_000m));

var withRaise = calculator.UseGrossToNet().ForYear(2026).Calculate(raise);
var newHire = calculator.UseGrossToNet().ForYear(2026).Calculate(hiredInMarch);
```

Months that come from somewhere else, such as a database, you can write yourself:

```csharp
var months = MonthsOfYear.AllMonths
    .Select(month => new MonthlyInput(month, 60_000m, workedDays: month == MonthsOfYear.March ? 20 : 30))
    .ToList();

var withAbsence = calculator.UseGrossToNet().ForYear(2026).Calculate(months);
```

## The situation of the employee

Every step returns a new calculation and leaves the one before as it is. So you can keep a calculation and use it for many
salaries, and a step whose result you do not use has no effect.

```csharp
var researcher = calculator.UseGrossToNet()
    .ForYear(2026)
    .WithEmployeeType(EmployeeTypeId.RnD5746)
    .WithEducation(EducationTypeId.Doctorate)
    .WithEmployerDiscount(EmployerSector.Other)
    .Calculate(MonthlyInput.Uniform(150_000m, workedDays: 30, rndDays: 25));

var pensioner = calculator.UseGrossToNet().ForYear(2026).AsPensioner().Calculate(60_000m);
var disabled = calculator.UseGrossToNet().ForYear(2026).WithDisability(DisabilityDegreeId.Second).Calculate(60_000m);

var family2021 = calculator.UseGrossToNet()
    .ForYear(2021)
    .WithAgi(AgiSettings.MarriedSpouseNotWorking(2))
    .Calculate(10_000m);
```

| Setting | Default | What it does |
|---|---|---|
| `WithEmployeeType` | `Standard` | Selects the premiums, taxes and incentives, see below |
| `WithEmployerDiscount` | none | The employer discount of Law 5510: 5 points in manufacturing; in other sectors 5 until January 2025, 4 until December 2025, then 2 |
| `WithDisability` | none | Deducts the amount of the degree from the income tax base |
| `AsPensioner` | no | SGDP instead of the SGK premium, no unemployment insurance |
| `WithMinWageExemption` | on | The exemption of 2022 and later. Switch it off for a second employer. Before 2022 it matters only for 17103 and 27103 |
| `WithAgi` | none | The minimum living allowance, until 2021: an `AgiSettings` with the spouse and the children |
| `WithEducation` | other personnel | The education that decides the income tax share of Law 5746 |
| `WithAgiIncludedInNet` | no | Net to gross only: the entered net wage contains AGI |

| `EmployeeTypeId` | For |
|---|---|
| `Standard` | A normal employee |
| `Teknokent4691`, `RnD5746` | R&D personnel in a technology development zone, or in an R&D or design centre |
| `Employer`, `EmployerTeknokent4691`, `EmployerRnD5746` | An owner's own wage, without premiums |
| `Law6111`, `Personnel17103`, `Personnel27103` | Employment incentives, named as in the premium declaration |
| `DomesticServices` | Household staff, 10 days a month or more |

## Results, errors and warnings

`Calculate` does not throw for wrong input. It returns the mistakes of the settings and of the months together. Months that could not be
made, for example by a `MonthPlan` that names no month, show that first and wrong amounts in them after it is corrected.

```csharp
var wrong = calculator.UseGrossToNet().ForYear(1999).Calculate(-1m);

var messages = wrong.IsFailure
    ? wrong.Errors.Select(error => $"{error.Code}: {error.Message}").ToList()
    : [];
```

A setting that has no effect, such as AGI in 2026, does not stop the calculation. It adds a warning:

```csharp
var ignored = calculator.UseGrossToNet().ForYear(2026).WithAgi(AgiSettings.Unmarried()).Calculate(60_000m);

var succeeded = ignored.IsSuccess;
var warnings = ignored.Warnings.ToList();
```

Amounts are not rounded. Round them where you show them.

`result.Value.ParameterRevision` names the wages and rates behind a result: the version of the library, or a hash of
[your own](#your-own-rates). Keep it with a payroll that you store.

## Without the fluent calls

Everything goes through one record, which you can also build yourself, for example from a form:

```csharp
var request = new SalaryCalculationRequest(
    CalculationMode.NetToGross,
    Year: 2026,
    Months: MonthlyInput.Uniform(50_000m),
    EmployerDiscount: EmployerSector.Manufacturing);

var fromRequest = calculator.Calculate(request);
```

## Dependency injection

With an `IServiceCollection services`:

```csharp
services.AddSalaryCalculator();
```

Then inject `ISalaryCalculator`, or `ISalaryCalculatorMetadata` for a form: it lists years, employee types, disability
degrees and education types, and says which settings have an effect.

```csharp
var metadata = SalaryCalculatorMetadataBuilder.Create();

var years = metadata.GetAvailableYears();
var hasRnDDays = metadata.IsCapabilityAvailable(Capability.RnDDaysInput, 2026, EmployeeTypeId.Teknokent4691);
```

## Your own rates

The wages, brackets and rates are two JSON files inside the library. To use a year before the next release, write a file with
that year and put it on top of them:

```csharp
var parameters = SalaryParameters.Embedded.WithYearsFromFile(yearsPath);
var custom = SalaryCalculatorBuilder.Create(parameters);
services.AddSalaryCalculator(parameters);
```

- **The file holds only the years that you add or correct.** It has the structure of
  [`year-constants.json`](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/assets/year-constants.json) of
  the release that you use. The other years stay those of the library, so a correction in a later release reaches them.
- **Rates that change** are in
  [`calculation-constants.json`](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/assets/calculation-constants.json).
  `WithConstantsFromFile` replaces that file, and `WithConstants` takes the data itself, for example a copy of
  `parameters.Constants` with one more period.
- **Another source:** `FromFiles` replaces both files, `FromJson` reads two texts, and `FromData` and `WithYears` take objects.
  When the source belongs to a web request, such as a database context, give `AddSalaryCalculator` a function that makes the
  parameters, and `ServiceLifetime.Scoped`.
- **Everything is checked at once, when the parameters are made.** A file that is missing or incomplete, or a rate that cannot be
  right, throws `SalaryCalculatorConfigurationException`. Its `Errors` name every value that cannot be right, with its place. A file
  that is not valid JSON, or has a name that is unknown or missing, gives its first fault only.
- **A file is read once.** After a change, make new parameters and a new calculator.

## Older .NET and older compilers

| Your project runs on | What you get |
|---|---|
| .NET 10 or .NET 11 | Supported and tested |
| .NET Framework 4.7.2 or later | Supported and tested on Windows. It also needs `System.Text.Json` and `System.Collections.Immutable`, which come with the package |
| Something else that knows .NET Standard 2.0, such as .NET 8 | The .NET Standard file. It is not tested or supported there |

A .NET Framework project uses C# 7.3 unless it says otherwise. The fluent calls work there and in Visual Basic. C# before version 9
cannot set the `init` properties of a record and has no `with`, so give a `SalaryCalculationRequest` its values in the constructor. The
examples above also use what such a project does not have by itself: add `using System.Linq;`, and write `new List<string>()` for `[]`.

## What it does not do

It is not legal or tax advice, and it does not file or store anything. It has no input yet for bonuses, the tax base of an earlier
employer, meal and transport allowances or private insurance. The employment incentives have examples checked
against the law; the public calculators we compared with do not cover them.

Two rules to know before you pay somebody with these numbers:

- **R&D wages above forty times the minimum wage, in a month with only some R&D days.** The texts leave room, and two public
  calculators give a smaller incentive than this library. Ask a tax adviser.
- **Pensioners, March 2023 to August 2024.** Some employers got 5 points off the premium of a new pensioner. The library has no
  setting for it.

The [roadmap](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/docs/ROADMAP.md) lists every known gap.

## License, credits and more

MIT, see [LICENSE](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/LICENSE).

The calculation was ported from the Angular project [maas-hesaplama](https://github.com/nuryagdym/maas-hesaplama) and then
checked against the law ([notices](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/THIRD-PARTY-NOTICES.md)).

- [Run the terminal or API example](https://github.com/Blind-Striker/turkish-salary-calculator/tree/master/playground)
- [Terms of Turkish payroll in English](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/GLOSSARY.md)
- [How the calculation works, with sources](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/docs/architecture/calculation.md)
- [Contributing](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/CONTRIBUTING.md)
- [Changes](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/CHANGELOG.md)
