# Changelog

What changes for a user of the library, by version. The format follows [Keep a Changelog](https://keepachangelog.com/).

## [Unreleased]

### Added

- The NuGet package now includes an icon.

### Documentation

- Clarified the README's rounding, minimum-wage floor, R&D-day input and result fields; the first example now prints its results.
- Corrected the monthly result descriptions for premiums, taxes and incentives. Calculation amounts are unchanged.
- Made the wrong-amount report form usable without code.

## [0.1.0] - 2026-12-27

The first release.

### Added

- Calculation of a whole year for 2016 to 2026: gross to net, net to gross, total employer cost to gross.
- Ten employee types, disability degrees, pensioners, R&D days and education, the minimum living allowance (AGI) until 2021
  and the minimum wage exemption since 2022.
- Employer premium rates by period, and the employer discount by sector (`WithEmployerDiscount`).
- Fluent calls that ask for the direction and then for the year. Every step is a value of its own, so a calculation can be kept and
  used again. `SalaryCalculationRequest.For(year, mode)` asks for both as well. They can be called from C# 7.3 and Visual Basic too.
- Months that differ: a raise, a partial month or a start in the middle of the year (`MonthPlan`).
- Input errors together, those of the settings and those of the months, and warnings for settings without effect.
- Metadata for forms: years, types, and which settings have an effect.
- Embedded parameters, a year of your own on top of them, or your own files, texts or objects (`SalaryParameters`). A rate, wage or
  type that cannot be right is refused when the parameters are made, and the exception names each of them.
- A month of a result by its name: `result.Value[MonthsOfYear.March]`.
- Each result names the wages and rates behind it (`ParameterRevision`).
- Parameter files name their format version. Another version, an unknown name and a name that stands twice are refused.
- Registration for dependency injection, also with parameters from a scoped service.
- One namespace for every public type: `using Turkish.HRSolutions.SalaryCalculator;` is enough.
- .NET 10 and .NET 11 with native AOT, .NET Framework 4.7.2, and a .NET Standard 2.0 file for everything else. The amounts and the public API
  are the same on all of them.

### Different from maas-hesaplama

- The employer's SGK premium is 20.75 % from September 2024 and 21.75 % from 2026, and SGDP 24.75 % from September 2024.
- The employer discount depends on sector and date.
- The minimum wage exemption is not reduced for disabled employees and pensioners (Income Tax Communiqué 319).
- The disability deduction is not divided by worked days (Income Tax Communiqué 203).
- The tax incentive of R&D wages stops at forty times the gross minimum wage from August 2025 (Law 7555).
- AGI: 85 % for a spouse without income and three children, and the additional AGI up to the net minimum wage in the last months of
  2016 and 2017 and from 2018 on.
- Law 4691 until January 2021: the wage for R&D days is free of tax for the employee.
- Law 5746 until February 2016: 90 % for a doctorate, 80 % for everybody else.
- 17103 and 27103 exist only from January 2018 to December 2022, and domestic work needs ten days a month. Anything else is refused.
  A pensioner with 17103 or 27103 is calculated without the incentive, with a warning.
- Total cost to gross and net to gross work for months with few worked days.
