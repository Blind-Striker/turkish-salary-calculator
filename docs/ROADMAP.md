# Roadmap

Date: 2026-12-26

What is next, what waits, and what is known to be wrong. Finished work leaves this page; `CHANGELOG.md` keeps it.

## Next

1. **2027.** The minimum wage is known: 42,966 TRY gross, SGK ceiling 386,694 TRY (Official Gazette 33471, 25 December 2026).
   The income tax brackets and the disability deductions are not published yet. The amounts for 2026 came out on
   31 December 2025, so expect them around New Year. Then follow
   [A new year](architecture/calculation.md#a-new-year). Until then the library refuses 2027 instead of guessing.
2. **License.** Ask the author of maas-hesaplama for written permission, then add `LICENSE`
   ([ADR-0009](adr/0009-no-package-before-the-license.md)). Nothing is published before.
3. **First release**, `0.1.0`, on nuget.org with Trusted Publishing.

4. **The guards of opencode-sdk-dotnet**, in this order: the clone detector's own tests, percentage ceilings and time limit; the
   suppression ledger, which counts every arbitration and finds dead ones; the guards over test code (weak assertions, real
   clock, size, mirrored folders, a budget for test infrastructure) and over leftover
   comments; the test roster; hang dumps, time limits and reports of the CI test runs; a
   shorter CI run for a change of only Markdown; the public API baseline, package
   validation and a consumer built from the packed package; benchmarks of the components of a calculation and of the first
   calculation in a process; logging and one owner of the interrupt signals in the tools.

## Known gaps

- **Test names.** Most of them join words after `Should` (`StartAtTheFirstBracket`); the rule asks for
  `Start_At_The_First_Bracket`. A test gets its new name when a change touches it.
- **Inline JSON in tests.** Four test classes hold small JSON files as raw strings over several lines; the rule wants fixture files.
- **Test folders.** About ten unit tests do not stand at the path of their subject, helpers and fixtures do not stand in
  `Support/` and `Fixtures/` yet, and the recorded results are files beside the test program instead of embedded resources.

- **R&D months in which only some days are for R&D, above the wage cap.** The texts leave room, and two public calculators read them
  differently ([calculation](architecture/calculation.md), "The R&D wage cap"). A ruling of the Revenue Administration would settle it.
- **Pensioners from March 2023 to August 2024.** Law 7438 gave the employers of some new pensioners 5 points off the SGDP
  premium. The library has no setting for it.
- **Custom providers are checked only roughly.** A year without a wage or a month without rates is found by the calculation
  (`CalculationFailed`), not when the calculator is created. A check of plausible ranges, for example a rate above 100 %, does
  not exist.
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
- Older frameworks after the first release: .NET 8, .NET Standard 2.0 and .NET Framework.
- `Validate(request)`: the errors and warnings of a request without a calculation.
- Requests and results that go through `System.Text.Json` and back.
- A separate package for the dependency injection extensions, if the dependency turns out to bother anybody.

**Around the library**
- A web interface that shows the API: the Angular original, or Blazor.
- A command line tool, for example with RazorConsole.
- A sandbox with more and better examples.
- The unit tests as a native AOT program; TUnit supports it.
- A container image of the sample API and a way to deploy it, for example AWS CDK.

**Ideas that need a reason first**
- Logging and tracing inside the library. A calculation takes microseconds and has no outside call to trace.
- A gRPC service.
- `CalculateAsync`. The calculation never waits for anything.
- A cache of results.
- Nx or another monorepo tool.
