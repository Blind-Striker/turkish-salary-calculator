# Turkish Salary Calculator for .NET

[![NuGet](https://img.shields.io/endpoint?url=https%3A%2F%2Fapi.localstackfor.net%2Fbadges%2Fpackages%2Fnuget%2FTurkish.HRSolutions.SalaryCalculator)](https://www.nuget.org/packages/Turkish.HRSolutions.SalaryCalculator) [![CI](https://github.com/Blind-Striker/turkish-salary-calculator/actions/workflows/ci.yml/badge.svg)](https://github.com/Blind-Striker/turkish-salary-calculator/actions/workflows/ci.yml) [![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/LICENSE)
[![Linux tests](https://img.shields.io/endpoint?url=https%3A%2F%2Fapi.localstackfor.net%2Fbadges%2Ftests%2Flinux%2Fblind-striker%2Fturkish-salary-calculator%2Fmaster&label=linux%20tests)](https://api.localstackfor.net/redirect/test-results/linux/blind-striker/turkish-salary-calculator/master)
[![Windows tests](https://img.shields.io/endpoint?url=https%3A%2F%2Fapi.localstackfor.net%2Fbadges%2Ftests%2Fwindows%2Fblind-striker%2Fturkish-salary-calculator%2Fmaster&label=windows%20tests)](https://api.localstackfor.net/redirect/test-results/windows/blind-striker/turkish-salary-calculator/master)
[![macOS tests](https://img.shields.io/endpoint?url=https%3A%2F%2Fapi.localstackfor.net%2Fbadges%2Ftests%2Fmacos%2Fblind-striker%2Fturkish-salary-calculator%2Fmaster&label=macos%20tests)](https://api.localstackfor.net/redirect/test-results/macos/blind-striker/turkish-salary-calculator/master)

A .NET library for developers adding Turkish payroll calculations (_bordro_) to their applications. It calculates a whole
year in three directions: gross to net (_brütten nete_), net to gross (_netten brüte_) and total employer cost to gross.
It covers 2016 to 2026, including premiums, income tax, stamp tax, the minimum wage exemption, the minimum living allowance
(_AGI_), disability, pensioners and R&D incentives.

- **Package targets:** .NET 10, .NET 11, .NET Framework 4.7.2+ and .NET Standard 2.0. Native AOT on .NET 10 and 11.
- **Verification:** tests use official payroll examples, results from six public calculators and comparisons with the original Angular project.
- **Memory:** a typical twelve-month calculation allocates about 6 KB in each direction.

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

var culture = System.Globalization.CultureInfo.InvariantCulture;
Console.WriteLine($"January net: {january.FinalNetSalary.ToString("N2", culture)} TRY");
Console.WriteLine($"December net: {december.FinalNetSalary.ToString("N2", culture)} TRY");
```

```text
January net: 47,356.62 TRY
December net: 42,640.40 TRY
```

Why does the same gross wage yield a lower net in December? The calculator applies income tax brackets to the cumulative
tax base since January. As the year progresses, more of the employee's pay can fall into a higher bracket.

| 60,000 TRY gross, 2026 | January | December |
|---|---:|---:|
| SGK premium and unemployment insurance | 9,000.00 | 9,000.00 |
| Income tax before the exemption | 7,650.00 | 13,770.00 |
| Exempt income tax | 4,211.33 | 5,615.10 |
| Stamp tax after the exemption | 204.70 | 204.70 |
| **Net wage** | **47,356.62** | **42,640.40** |

Each displayed amount is rounded independently to two decimal places. The calculation uses unrounded amounts, so adding
the displayed rows can differ from the displayed net by a kuruş. Round only when displaying the result.

Create the calculator once and share it. It is thread-safe and keeps no state between calculations.

The examples below reuse `calculator` and assume a modern C# console project with implicit usings.
The fluent methods also work in C# 7.3 and Visual Basic. In C# 7.3, put the code inside `Main` and import `System`
and `System.Linq` alongside `Turkish.HRSolutions.SalaryCalculator`.

## The other two directions

```csharp
var netToGross = calculator.UseNetToGross().ForYear(2026).Calculate(50_000m);
var costToGross = calculator.UseTotalToGross().ForYear(2026).Calculate(100_000m);
```

A net of 50,000 TRY needs 63,697.50 TRY gross in January. A budget of 100,000 TRY pays for 80,808.08 TRY gross.

The gross and the net wage that you enter belong to a full month of 30 days. The total cost belongs to the days that were
worked.

**The minimum wage is a floor for the full-month gross wage.** For a month with a positive salary and worked days, all three
directions raise a lower full-month gross to that floor, without a warning. The gross wage is then prorated for the worked days;
a zero salary or zero worked days gives a zero-pay month. A budget of 10,000 TRY for 30 worked days in 2026 therefore costs
40,874.63 TRY. Check the month's `CalculatedGrossSalary`, `FinalNetSalary` or `EmployerTotalCost` against your intended amount,
allowing for worked days.

## Raises, partial months and new hires

A `MonthPlan` starts with twelve equal months and changes some of them. `From` holds until December or the next `From`, and
`Only` is for one month:

```csharp
var plan = MonthPlan.All(60_000m)
    .From(MonthsOfYear.July, 75_000m)
    .Only(MonthsOfYear.March, workedDays: 20);

var planned = calculator.UseGrossToNet().ForYear(2026).Calculate(plan);
```

Unspecified values carry over. `Only` takes precedence over `From` regardless of call order. If the same method sets the
same field twice for a month, the last call wins. For a March hire, set January and February to zero:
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

If you already have monthly data, pass twelve `MonthlyInput` values in order from January to December:

```csharp
var months = MonthsOfYear.AllMonths
    .Select(month => new MonthlyInput(month, 60_000m, workedDays: month == MonthsOfYear.March ? 20 : 30))
    .ToList();

var withAbsence = calculator.UseGrossToNet().ForYear(2026).Calculate(months);
```

## Employee types and payroll settings

Each step returns a new calculation, so you can reuse a configuration for several salaries. Chain the calls or keep
the returned value. Calling a method such as `AsPensioner()` and discarding its result leaves the original unchanged.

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

**R&D days must be entered explicitly.** Choosing `RnD5746` or `Teknokent4691` does not set them. They default to zero,
including with `Calculate(amount)`. The calculation then gives no incentive for R&D days and no warning about missing days.
Set `rndDays` in `MonthlyInput.Uniform` as above, or in a `MonthPlan`. It cannot exceed `workedDays`.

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
| `Standard` | An employee without a special employment incentive |
| `Teknokent4691`, `RnD5746` | R&D personnel in a technology development zone, or in an R&D or design centre |
| `Employer`, `EmployerTeknokent4691`, `EmployerRnD5746` | An owner's own wage, without premiums |
| `Law6111`, `Personnel17103`, `Personnel27103` | Employment incentives, named as in the premium declaration |
| `DomesticServices` | Household staff, 10 days a month or more |

## Results, errors and warnings

For user input, check `IsSuccess` before reading `Value`. `Calculate` reports invalid settings and monthly values together
in `Errors`. If a `MonthPlan` cannot produce its months, fix the plan first. The calculator can then check the amounts.
Passing a null request throws `ArgumentNullException`.

```csharp
var wrong = calculator.UseGrossToNet().ForYear(1999).Calculate(-1m);

var messages = wrong.IsFailure
    ? wrong.Errors.Select(error => $"{error.Code}: {error.Message}").ToList()
    : [];
```

In C# 7.3, use `new System.Collections.Generic.List<string>()` in place of `[]`.

Some settings produce warnings while the calculation still succeeds. For example, AGI has no effect in 2026:

```csharp
var ignored = calculator.UseGrossToNet().ForYear(2026).WithAgi(AgiSettings.Unmarried()).Calculate(60_000m);

var succeeded = ignored.IsSuccess;
var warnings = ignored.Warnings.ToList();
```

`NetSalary` is the net before AGI; `FinalNetSalary` includes it. `EmployeeIncomeTax` and `StampTax` are amounts before
subtracting their separately reported exemptions. `EmployerTotalCost` is the employer's cost after applicable exemptions
and discounts.

`result.Value.ParameterRevision` identifies the parameters used for the calculation: the package version for embedded
data, or a hash of your [custom parameters](#custom-years-and-rates). Save it alongside the payroll for traceability.

## Build a request directly

The fluent methods build a `SalaryCalculationRequest`. You can also create the record directly, for example from form data:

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

## Custom years and rates

The package embeds two JSON files containing wages, tax brackets and rates. To add or override a year, set `yearsPath`
to the path of a JSON file containing that year. Use the resulting parameters directly or register them with `services`:

```csharp
var parameters = SalaryParameters.Embedded.WithYearsFromFile(yearsPath);
var custom = SalaryCalculatorBuilder.Create(parameters);
services.AddSalaryCalculator(parameters);
```

- **Year overrides:** follow the structure of
  [`year-constants.json`](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/assets/year-constants.json)
  in your installed version. Include only the years you want to add or replace. Other years still receive package updates.
- **Rates that change** are in
  [`calculation-constants.json`](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/assets/calculation-constants.json).
  `WithConstantsFromFile` replaces that file, and `WithConstants` takes the data itself, for example a copy of
  `parameters.Constants` with one more period.
- **Another source:** `FromFiles` replaces both files, `FromJson` reads two texts, and `FromData` and `WithYears` take objects.
  When the source belongs to a web request, such as a database context, give `AddSalaryCalculator` a function that makes the
  parameters, and `ServiceLifetime.Scoped`.
- **Validation:** creating `SalaryParameters` from a missing file or invalid data throws
  `SalaryCalculatorConfigurationException`. Its `Errors` list identifies invalid values and their locations.
  Malformed JSON and missing or unknown properties stop at the first parsing error.
- **A file is read once.** After a change, make new parameters and a new calculator.

## Scope and known limitations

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
