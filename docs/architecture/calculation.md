# How a payroll is calculated

Date: 2026-12-26

The path of one request, the rules with their sources, and what to do for a new year. Terms are in the
[glossary](../../GLOSSARY.md).

## The path

| Step | Code | What it does |
|---|---|---|
| 1 | `RequestValidator` | Refuses wrong input, collects warnings, and finds the parameters of the year and the employee type |
| 2 | `SalaryCalculatorService` | Puts together what stays the same in all twelve months |
| 3 | `YearCalculator` | Goes through the twelve months and carries three running totals |
| 4 | `MonthCalculator` | Calculates one month, or searches its gross wage |
| 5 | `SnapshotComposer` | Builds the result and adds up the months |

`CalculationFormulasDomainService` holds the formulas of the law as pure functions. Parameters are data in `assets/`:
`year-constants.json` for wages, brackets and disability deductions of each year, `calculation-constants.json` for premium
rates by period, stamp tax, employee types, AGI and education. `ParameterValidator` refuses numbers that cannot be right, before
the first calculation.

## One month, from gross to net

1. **Gross.** The entered wage, but at least the minimum wage, then the share of the worked days (a month has 30).
2. **SGK base.** The gross wage up to the SGK ceiling, for the worked days.
3. **Employee's premiums.** 14 % SGK and 1 % unemployment insurance. A pensioner pays 7.5 % SGDP and nothing else.
4. **Income tax base.** Gross minus these premiums minus the disability deduction, but not below zero. The deduction is
   [not divided by worked days](#the-disability-deduction).
5. **Income tax.** The brackets apply to the sum of the bases since January, so the month pays the part it adds.
6. **Stamp tax.** 0.759 % of the gross wage.
7. **Exemption.** Since 2022, the taxes on the minimum wage are given back. Before, AGI does something similar.
8. **Net.** Gross minus premiums and taxes plus the exemption.

The employer pays premiums on the same SGK base and passes the withheld taxes on to the state. Discounts and incentives
reduce that. The sum with the net wage and AGI is the total cost.

**AGI, until 2021.** The minimum wage times the first tax rate times a share for the family: 50 % for the employee, 10 % for a
spouse without income, 7.5 % for each of the first two children, 10 % for the third and 5 % for each other child, at most 85 % and
never more than the income tax. An unmarried employee can have supported children too.

**The additional AGI, October to December 2016, September to December 2017, and 2018 to 2021.** When the tax brackets push the net wage of a full month below the net minimum wage of an
unmarried employee, AGI makes up the difference (Income Tax Communiqués 294, 299 and 303; the first two name the net wage), but not when days without pay are the
reason. The communiqué also leaves out a drop that a premium caused. The library takes every entered wage as the regular one and
knows no premiums, so enter such a year without the premium. Verginet leaves the whole rule out.

**R&D days of law 4691 until January 2021.** The wage for these days was free of income tax and stamp tax **for the employee**, so
it is not in the tax base of later months either. Law 7263 (3 February 2021) turned this into the incentive below.

**R&D days, law 4691 and 5746.** The income tax and stamp tax of the R&D days stay with the employer (for 5746, a share that
depends on the education and was lower until February 2016, Law 6676), and half of the SGK premium that remains after the discount is paid by the state. Since 2022 the
stamp tax exemption of these days counts in the net wage.

**Who gets the stamp tax that is not charged, before 2022.** The library leaves it with the employer. For 17103 and 27103 the published
support of the employer contains it. For 4691 and 5746 the law only says that no stamp tax is charged; SGK Circular 2020/20, section 9.1,
takes it off between gross and net (8,000 net are 11,190.22 gross), for an agreed net wage. No text was found that decides it for an
agreed gross wage, so there this is an interpretation.

**The R&D wage cap.** For payments from 1 August 2025 the tax incentive covers a monthly wage of at most forty times the gross
minimum wage: 1,040,220 TRY in 2025, 1,321,200 TRY in 2026 (Law 7555; Income Tax Communiqué 331 for 4691 and Communiqué 10 on
5746, Official Gazette 33007, 4 September 2025).

- The tax on the capped amount is computed on top of the tax bases of the earlier months (331, example 3). The minimum wage
  exemption is taken off it, and for 5746 the share of the education is applied last.
- The stamp tax exemption has the same cap, for both laws.
- With R&D days below the worked days, the incentive is the share of these days in the tax, but never more than in a month with
  only R&D days. No communiqué has an example for this. The share follows Communiqué 4 on 5746, article 3(8), and the limit
  Communiqué 331, article 3(2).
- **This is an interpretation.** The texts speak of the wage "for these duties" and of the share of the time, so they apply the cap to
  the R&D part of the wage and not to the whole wage. They do not say how to divide brackets, premiums and the minimum wage
  exemption between the two kinds of work. focusarge.com and pdks.ai take the share of the capped tax of the whole wage, which gives
  a smaller incentive. Ask a tax adviser before you rely on such a month.

## The disability deduction

A monthly wage gets the whole monthly amount, also in a month with unpaid days. What was read, on 26 December 2026:

1. Law: Income Tax Law, article 31, gives monthly amounts and says nothing about days.
2. Communiqués: 203, section I, applies "the monthly amounts, even if it covers only a part of a period" to a wage that is paid by the
   month, and daily amounts to a wage that is paid by the day. Nothing in 222 changes that.
3. Ruling: Revenue Administration, 12 July 2011, GVK-31-2-509: a salary for 25 days gets the monthly amount. Read in a copy.
4. Worked example of an official text: none found.
5. Public calculators: hesaplama.net gives the whole amount.
6. This library: it divided the amount until December 2026, as the Angular original does.

The library knows monthly wages only. **An interpretation:** before 2022 the deduction also lowers the tax on the minimum wage that the
state gives up for 17103 and 27103. Communiqué 304 has no example with a disability.

## The minimum wage exemption

Income Tax Communiqué 319 (Official Gazette 31732, 27 January 2022) says how to compute it, and its details surprise:

- The exempt base is the minimum wage minus 14 % and 1 %, **for everybody**. Neither disability nor a pensioner's premium
  changes it (articles 5 and 6, examples 4 and 6).
- It has its own cumulative base and its own bracket, so it grows during the year (example 6).
- It is not divided by worked days.
- A person hired during the year starts at zero (examples 7 and 15).
- The exemption can never be larger than the tax itself.
- With two employers it applies only at the one that pays more. The library sees one employer; the caller switches the
  exemption off for the other.

## Employer rates by period

| From | SGK | SGDP | Discount, manufacturing | Discount, other sectors | Source |
|---|---:|---:|---:|---:|---|
| 2016 | 20.5 % | 24.5 % | 5 | 5 | Law 5510, articles 30 and 81 |
| September 2024 | 20.75 % | 24.75 % | 5 | 5 | Law 7524, Official Gazette 32620, 2 August 2024 |
| February 2025 | 20.75 % | 24.75 % | 5 | 4 | Law 7538, 15 January 2025 |
| January 2026 | 21.75 % | 24.75 % | 5 | 2 | Law 7566, Official Gazette 33112, 19 December 2025 |

Manufacturing keeps its 5 points until the end of 2027 (Presidential Decision 12145, Official Gazette 33470, 24 December
2026). The discount is not for pensioners.

The SGK ceiling is 6.5 times the minimum wage in 2016, 7.5 times from 2017 and 9 times from 2026. It is written as an amount
beside each minimum wage.

## The search

Net to gross and total cost to gross halve a range until the result is within 0.0001 TRY, about thirty steps. An estimate
predicts most of them, and two calculations check the prediction. Every calculation runs the same formulas as gross to net, so
there is one implementation of every rule.

- **Net:** the entered net belongs to a full month. Where the net wage jumps over it, the closest gross wage is the answer.
- **Total cost:** the entered cost belongs to the worked days. When no gross wage gives it, the calculation fails.

A result below the minimum wage is raised to it, so the net or the cost can then be higher than what was entered.

A step works on `readonly struct` values and allocates nothing ([ADR-0008](../adr/0008-allocate-only-the-result.md)). Do
not reorder an expression: the last digits of a `decimal` depend on the order.

## Employee types

The flags in `calculation-constants.json` decide which rules apply. `EmployeeTypeConstant` explains each one.

| Id | Type | Different from a standard employee |
|---:|---|---|
| 1 | Standard | |
| 2 | Teknokent (4691) | R&D days: taxes stay with the employer, half of the employer's SGK premium is paid by the state |
| 3 | R&D (5746) | As 2, with an income tax share by education: 80, 90 or 95 % |
| 4 | 6111 | The state pays the employer's whole SGK premium |
| 5 | Employer | No premiums |
| 6 | 27103 | January 2018 to December 2022. The state pays premiums, and before 2022 taxes, on the minimum wage |
| 7 | 17103 | As 6, up to the minimum wage divided by the sum of all premium rates |
| 8, 9 | Employer with 4691 or 5746 | No premiums; taxes of R&D days as 2 and 3 |
| 10 | Domestic worker | At least ten days a month; under that another premium applies, and the library refuses. No income tax and no stamp tax |

## Where the result differs from Angular

On purpose, and only here:

- the whole disability deduction in a month with fewer than 30 worked days, where the original divides it;
- employer rates and the discount by period; the original has one value for every year;
- the exemption of disabled employees and pensioners since 2022;
- the R&D wage cap since August 2025;
- a search in a month with few worked days, where the original ends too early;
- 85 % AGI, not 80 %, for a spouse without income and three children, and the additional AGI;
- the wage for R&D days of law 4691 until January 2021, and the education rates of law 5746 until February 2016;
- 17103 and 27103 only from January 2018 to December 2022, and never for a pensioner.

The comparison tests give the library Angular's constants and expect the exact effect of the other exemption. Every field
must then match to one kuruş.

## A new year

Three publications are needed, and a year is not added before all three are out. Never use figures from the press.

| What | Where | When |
|---|---|---|
| Gross minimum wage, and the SGK ceiling derived from it | Decision of the minimum wage commission, Official Gazette | End of December |
| Income tax brackets **for wages** | Income tax communiqué, Official Gazette | 30 or 31 December |
| Disability deductions | The same communiqué | The same |

1. Add the year to `assets/year-constants.json`. The bracket limits for wages differ from the general ones in the upper
   brackets.
2. Look for a change of premium rates, of the ceiling factor or of the discount. The laws of July and December are the usual
   place. A change is a new period in `calculation-constants.json`, first in the list, and new rows in
   `PayrollConstantsTests`.
3. Copy the published tables of the year into `Reference/OfficialYear.cs`, from the source and not from step 1. Then
   `EveryParameterHasAWitnessTests` names every number that nothing confirms yet.
4. Read results for the new year from a public calculator and add them to `Reference/calculator-references.tsv`: a wage at
   the minimum, in the middle and above the ceiling, and a pensioner.
5. A raise in July is a second entry in `minGrossWages`, latest first.
6. Update the README, the changelog and, when Angular follows, the submodule, the recording and `LatestAngularYear`.
