# Roadmap

Date: 2026-12-26

What is next, what waits, and what is known to be wrong. Finished work leaves this page; `CHANGELOG.md` keeps it.

## Next

1. **2027.** The minimum wage is in (Official Gazette 33471, 25 December 2026). The income tax brackets and the disability
   deductions of 2027 are not published yet. The amounts for 2026 came out on 31 December 2025, so expect them around
   New Year. Figures in the press are estimates; do not use them.
2. **License.** Ask the author of maas-hesaplama for written permission, then add `LICENSE`
   ([ADR-0009](adr/0009-no-package-before-the-license.md)). Nothing is published before.
3. **First release**, `0.1.0`, on nuget.org with Trusted Publishing.

## Known gaps

- **R&D, 6111, 17103 and 27103 have one witness only.** No public calculator was found that covers these employee types, so
  their amounts equal the Angular project and are not confirmed by a second source.
- **17103** divides the minimum wage by the sum of all premium rates. That sum changed with the employer rates in 2024 and
  2026. Check the current rule in the circulars of the SGK.
- **Two employers in one year, carried-over premium bases (_devreden matrah_), bonuses and private insurance** are not
  modelled.
- **A person hired during the year:** the exemption restarts at zero (Communiqué 319, example 15). A month without wage
  gives that result here; a move from one employer to another inside one month does not.

## Later

Nothing here has a date.

**For users of the library**
- Names and descriptions in English beside Turkish, outside the parameter files.
- An employee type without a default, for customers with their own parameter files.
- Own values for one year on top of the embedded ones, without a full file.
- Older frameworks (.NET 8, .NET Standard, .NET Framework), when somebody needs them.
- A separate package for the dependency injection extensions, if the dependency turns out to bother anybody.

**Around the library**
- A web interface that shows the API: the Angular original, or Blazor.
- A command line tool.
- A container image of the sample API and a way to deploy it.

**Ideas that need a reason first**
- Logging and tracing inside the library. A calculation takes microseconds and has no outside call to trace.
- A gRPC service.
- `CalculateAsync`. The calculation never waits for anything.
- A cache of results.
- Nx or another monorepo tool.
