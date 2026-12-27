# The library is MIT, with attribution to the original

Date: 2026-12-27

The library is licensed under MIT and names maas-hesaplama as its origin. The calculation began as a port of that project,
which carries no license file; until this decision, a package waited for the written permission of its author. The
maintainer decided not to wait: the formulas are those of the law, and the code was written again for .NET and corrected
where the original departed from the law.

## Consequences

- `THIRD-PARTY-NOTICES.md` and the README name the original project, and both files are in the package.
- The recorded results remain a test reference ([ADR-0001](0001-the-law-decides.md)). No upstream source file enters
  this repository or the package.
- If the author of the original objects, the maintainer decides anew before the next release.
- The publish workflow keeps refusing a package without its license.
