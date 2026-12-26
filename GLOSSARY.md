# Turkish payroll

The language of this library. The Turkish term is the one in the law and on a payslip; the English term is the one in the
code. Terms of the law come first, then the terms of the calculation.

## Language

### Wages

**Gross wage** (_brüt ücret_):
The agreed monthly wage before any deduction. It belongs to a full month of 30 days.

**Calculated gross wage** (_bordroya esas brüt_):
The gross wage for the days that were worked in the month.

**Net wage** (_net ücret_):
What is left of the calculated gross wage after the employee's premiums and taxes, with the minimum wage exemption
already given back.

**Final net wage** (_ele geçen_):
The net wage plus the minimum living allowance. Since 2022 it is the same as the net wage.
_Avoid_: take-home pay

**Total cost** (_işveren maliyeti_):
Everything that the month costs the employer: the final net wage and every premium and tax that the employer pays to
the state, after discounts and exemptions.

**Minimum wage** (_asgari ücret_):
The lowest gross wage that the commission sets. Several exemptions and the social security ceiling derive from it.

**Minimum wage period**:
The months in which one minimum wage applies. 2022 and 2023 have two, because of the raise in July.

### Premiums

**SGK premium** (_SGK primi_):
The social security premium for a normal employee. The employee and the employer each pay a share.
_Avoid_: SSK, which is the name of the institution before 2006

**SGDP** (_sosyal güvenlik destek primi_):
The premium for a pensioner who works. It replaces the SGK premium, and a pensioner pays no unemployment insurance.

**Unemployment insurance** (_işsizlik sigortası_):
A separate premium on the same base, with a share for the employee and one for the employer.

**SGK base** (_prime esas kazanç_):
The part of the wage on which premiums are computed: the calculated gross wage, but not more than the SGK ceiling.
For a month with fewer than 30 days the ceiling is divided in the same way.

**SGK ceiling** (_SGK tavanı_):
The upper limit of the SGK base, a multiple of the minimum wage: 6.5 in 2016, 7.5 from 2017, 9 from 2026.

**Employer discount** (_5510 işveren indirimi_):
Points that the state takes off the employer's SGK premium (Law 5510, article 81). It depends on the date and on the
sector: 5 points for everyone until January 2025; outside manufacturing 4 points from February 2025 and 2 points from
January 2026.
_Avoid_: 5746 discount, which names another law

**Sector** (_imalat, imalat dışı_):
Whether the employer is in manufacturing. It decides the employer discount and nothing else.

### Taxes

**Income tax base** (_gelir vergisi matrahı_):
The calculated gross wage minus the employee's premiums and the disability deduction.

**Cumulative income tax base** (_kümülatif matrah_):
The sum of the income tax bases since January. It decides the bracket, so a month's tax depends on the months before.

**Income tax bracket** (_vergi dilimi_):
A range of the cumulative income tax base with one rate.

**Stamp tax** (_damga vergisi_):
A flat tax on the calculated gross wage.

**Minimum wage exemption** (_asgari ücret istisnası_):
Since 2022, the income tax and the stamp tax on the minimum wage are not taken from any employee. The exempt income tax
is computed from the minimum wage alone, with its own cumulative base; neither disability nor retirement changes it.

**Minimum living allowance** (_asgari geçim indirimi, AGI_):
Until 2021, a part of the income tax that was given back, depending on the spouse and the children. The minimum wage
exemption replaced it.

**Disability deduction** (_engellilik indirimi_):
An amount that a disabled employee deducts from the income tax base, by degree.

**Disability degree** (_engellilik derecesi_):
First (80 % and more), second (60 to 79 %) or third (40 to 59 %).

### Employees

**Employee type** (_çalışan tipi_):
The legal situation that decides which premiums, taxes and incentives apply. The library has ten.

**Teknokent employee** (_4691_):
Works in a technology development zone. The taxes on R&D days stay with the employer, and the state pays half of the
employer's SGK premium for them.

**R&D employee** (_5746_):
Works in an R&D or design centre. As a Teknokent employee, but the share of the income tax that stays with the employer
depends on the education.

**R&D days** (_Ar-Ge günü_):
The worked days of a month that count for these incentives. They never exceed the worked days.

**Additional AGI** (_ilave asgari geçim indirimi_):
In the last months of 2016 and 2017 and from 2018 on, AGI also makes up a net wage that the tax brackets push below the net minimum wage. Ended with AGI.

**6111, 17103, 27103**:
Employment incentives, named as in the premium declaration. 6111 pays the employer's whole SGK premium. 17103 and 27103
pay premiums and taxes up to a limit that derives from the minimum wage.

**Employer** (_işveren_):
An owner who draws a wage from the own company and pays no premiums on it.

**Domestic worker** (_ev hizmetleri_):
Works in a private household for ten days a month or more. The wage is free of income tax and stamp tax.

### Calculation

**Calculation mode**:
Which amount is known: the gross wage, the net wage or the total cost. In the last two the gross wage is searched.

**Request**:
Everything that one calculation of one year needs: the year, twelve monthly inputs and the employee's situation.

**Monthly input**:
The known amount, the worked days and the R&D days of one month.

**Fill forward / fill backward**:
Two ways to write twelve monthly inputs with a few entries. Forward, an entry holds until the next one, and the first is
January. Backward, an entry holds since the one before, and the last is December.

**Snapshot**:
The result for a year: its totals, its averages and the breakdown of each month.

**Warning**:
A setting that has no effect for this request, for example an allowance for 2026. The calculation goes on without it.
_Avoid_: validation error

**Capability**:
A setting that can have an effect for a year, an employee type and a mode. A user interface asks for it to enable its fields.

**Known difference**:
A difference between this library and another calculator that is explained by a source.
