# Vision

Date: 2026-12-26

**A .NET developer can calculate a Turkish payroll to the kuruş, for any year the library supports, without knowing the
law, and can see where every amount comes from.**

## Who it is for

.NET developers who need payroll numbers in their own code: HR and payroll software, back ends, budgeting tools, and
research and development centres that report personnel cost.

## What done means

- A calculation gives the amounts that the law gives. Where the law and another calculator disagree, the law wins, and
  the difference is written down with its source ([ADR-0001](adr/0001-the-law-decides.md)).
- Every number that changes with time is data with a start date. A new year needs no new code.
- The library is small and fast: it runs on every supported .NET, as native AOT too, and allocates little more than the
  result it returns ([ADR-0008](adr/0008-allocate-only-the-result.md)).
- The simple case is one line. The special cases are there when they are needed.

## What it is not

- Not a payroll system: it stores nothing, files nothing and pays nobody.
- Not legal or tax advice.
- Not defined by its playground. The sample API shows the library; it does not set its scope.

## How it is used

- Every design, plan and brief starts with the bold sentence above and says what it does for it.
- Only the maintainer changes this page.
