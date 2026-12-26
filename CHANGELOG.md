# Changelog

What changes for a user of the library, by version. The format follows [Keep a Changelog](https://keepachangelog.com/).

## Unreleased

Nothing has been published yet. This is what the first release contains.

### Added

- Calculation of a whole year for 2016 to 2026: gross to net, net to gross, total employer cost to gross.
- Ten employee types, disability degrees, pensioners, R&D days and education, the minimum living allowance (AGI) until 2021
  and the minimum wage exemption since 2022.
- Employer premium rates by period, and the employer discount by sector (`WithEmployerDiscount`).
- All input errors at once, and warnings for settings without effect.
- Metadata for forms: years, types, and which settings have an effect.
- Embedded parameters, or your own files or providers. Registration for dependency injection.
- .NET 10 and .NET 11, native AOT.

### Different from maas-hesaplama

- The employer's SGK premium is 20.75 % from September 2024 and 21.75 % from 2026, and SGDP 24.75 % from September 2024.
- The employer discount depends on sector and date.
- The minimum wage exemption is not reduced for disabled employees and pensioners (Income Tax Communiqué 319).
- The tax incentive of R&D wages stops at forty times the gross minimum wage from August 2025 (Law 7555).
- Total cost to gross and net to gross work for months with few worked days.
