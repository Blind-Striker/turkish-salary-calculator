# Roadmap

Date: 2026-12-27

What is next, what waits, and what is known to be wrong. Finished work leaves this page; `CHANGELOG.md` keeps it.

## Next

1. **2027.** The minimum wage is known: 42,966 TRY gross, SGK ceiling 386,694 TRY (Official Gazette 33471, 25 December 2026).
   The income tax brackets and the disability deductions are not published yet. The amounts for 2026 came out on
   31 December 2025, so expect them around New Year. Then follow
   [A new year](architecture/calculation.md#a-new-year). Until then the library refuses 2027 instead of guessing.
2. **What a real payroll also has**, decided by the maintainer on 26 December 2026. The first two come before the web interface,
   the third with it. Each starts with the checks of [Claims about the law](engineering/workflow.md#claims-about-the-law); so far
   only a web search was made.
   - **The tax base of an earlier employer.** One input: the income tax base that an employee brings along after a change of job.
     hesaplama.net asks for it, so it can be a witness.
   - **Bonuses.** A payment that is not a wage, in the month in which it is paid. What lies above the SGK ceiling moves on to the
     next two months (Law 5510, article 80). muhasebenews.com calculates it. Until then a bonus can be added to the gross wage of
     its month, which is right as long as the month stays below the ceiling.
   - **Meal and transport allowances and private insurance premiums**, each with its limits.
3. **A web interface** that shows the API: the Angular original, or Blazor.

## Open questions

- **Where the project lives, and what is built on it.** The repository belongs to the maintainer's own account on GitHub, and the
  package is published under the maintainer's own account on nuget.org. Does the project get an organization of its own, and do
  tools around Turkish payroll join the library there? A published package can move: its owner adds the new owner, who confirms, and
  then leaves ([package owners](https://learn.microsoft.com/nuget/nuget-org/publish-a-package#manage-package-owners-on-nugetorg)).
  The Trusted Publishing policy names a package owner and a repository, so check it after a move of either.
- **Reserving the package name.** Whoever publishes an id first owns it. For the prefix `Turkish.HRSolutions.*` the maintainer
  applies by mail to account@nuget.org. NuGet can refuse; it asks, among other things, whether the prefix
  [clearly identifies its owner](https://learn.microsoft.com/nuget/nuget-org/id-prefix-reservation#id-prefix-reservation-criteria).
  With a reservation, nobody else can publish a new id under the prefix, and the owner's packages show a check mark.

## Known gaps

- **Recorded Angular scenarios.** The 170 rows contain 160 distinct inputs; the ten repeated inputs also repeat their
  monthly results. Before retiring a case, check which behaviour only it protects, starting with the 16 cost-to-gross
  rows. Move unique checks to independently sourced reference cases where possible. Keep the others until another test
  catches the same fault. Follow [Gardening](engineering/slop-review.md#gardening) before removing tests in bulk.
- **Test names.** Most of them join words after `Should` (`StartAtTheFirstBracket`); the rule asks for
  `Start_At_The_First_Bracket`. A test gets its new name when a change touches it.
- **Inline JSON in tests.** Four test classes hold small JSON files as raw strings over several lines; the rule wants fixture files.
- **Test folders.** Helpers and fixtures of the library's tests do not stand in `Support/` and `Fixtures/` yet, and the recorded
  results are files beside the test program instead of embedded resources.
- **R&D months in which only some days are for R&D, above the wage cap.** The texts leave room, and two public calculators read them
  differently ([calculation](architecture/calculation.md), "The R&D wage cap"). A ruling of the Revenue Administration would settle it.
- **Pensioners from March 2023 to August 2024.** Law 7438 gave the employers of some new pensioners 5 points off the SGDP
  premium. The library has no setting for it.
- **Bonuses, a tax base from an earlier employer, meal and transport allowances and private insurance** are not modelled; see
  point 2 above. Two employers at the same time are not modelled either, and are not planned.
- **A person hired during the year:** the exemption restarts at zero (Communiqué 319, example 15). A month without wage
  gives that result here; a move from one employer to another inside one month does not.

## Later

Nothing here has a date.

**For users of the library**
- Names and descriptions in English beside Turkish, outside the parameter files.
- An employee type without a default, for customers with their own parameter files.
- `Validate(request)`: the errors and warnings of a request without a calculation.
- Requests and results that go through `System.Text.Json` and back.
- A separate package for the dependency injection extensions, if the dependency turns out to bother anybody.

**Around the library**
- A command line tool, for example with RazorConsole.
- The unit tests as a native AOT program; TUnit supports it.
- A container image of the sample API and a way to deploy it, for example AWS CDK.

**Ideas that need a reason first**
- Logging and tracing inside the library. A calculation takes microseconds and has no outside call to trace.
- A gRPC service.
- `CalculateAsync`. The calculation never waits for anything.
- A cache of results.
- Nx or another monorepo tool.
