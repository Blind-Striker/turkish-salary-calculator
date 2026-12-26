# Security

Report a vulnerability [privately on GitHub](https://github.com/Blind-Striker/turkish-salary-calculator/security/advisories/new),
not in a public issue. Only the latest version gets fixes.

The library reads no network and stores nothing. It parses parameter files from a path that you choose: treat that path as
trusted configuration, not as user input.

A wrong payroll amount is not a vulnerability. Report it with the issue form.
