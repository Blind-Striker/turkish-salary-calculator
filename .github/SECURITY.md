# Security Policy

## Supported Versions

The supported line is the latest release on NuGet.org; until the first one, it is `master`. Security patches are prioritized by CVSS v3.0 rating:

### Security Patch Policy

| CVSS v3.0 | Latest release |
| --------- | ------------- |
| 9.0-10.0  | ✅ Fixed and released as soon as a fix exists |
| 4.0-8.9   | ✅ Most recent release |
| < 4.0     | ⚠️ Best effort |

## Reporting a Vulnerability

We take security bugs seriously. We appreciate your efforts to disclose findings responsibly, and
will make every effort to acknowledge your contribution.

**Security Infrastructure**: this repository has GitHub secret scanning and push protection
enabled, so credentials committed by mistake are caught at push time.

### Preferred Method: GitHub Security Advisories

1. Go to the [Security tab](https://github.com/Blind-Striker/turkish-salary-calculator/security) of this
   repository
2. Click **"Report a vulnerability"**
3. Fill out the security advisory form with details about the vulnerability

This keeps the report private between you and the maintainer until a fix is available.

### Public Issues

For **non-security** bugs, please use the
[GitHub Issues](https://github.com/Blind-Striker/turkish-salary-calculator/issues) tracker. Never file a
suspected vulnerability as a public issue. A wrong payroll amount is not a vulnerability; it has a form of its own.

## Scope

This policy covers the library in this repository, and the repository's own tooling and workflows.

Two things are explicitly **out of scope**:

- **The sample API and the sandbox.** They show the library and are not made for production.
- **The read-only upstream checkout under `external/`.** It is evidence, not shipped code.

The library reads no network and stores nothing. It parses parameter files from a path that the application chooses: treat
that path as trusted configuration, not as user input.

Reports we are particularly interested in: an input that makes a calculation run without end or use memory without limit,
and anything in the build or release that lets somebody else's code into a package.

## Response Timeline

We aim to respond to security vulnerability reports within **48 hours** and will keep you informed
throughout the process of fixing the vulnerability.

## Security Updates

Security updates are released as soon as possible after a vulnerability is confirmed and a fix is
available. We will:

1. Confirm the problem and determine the affected versions
2. Audit the code for similar problems
3. Prepare fixes for all supported versions
4. Release new versions as quickly as possible

## Comments on this Policy

If you have suggestions on how this process could be improved, please submit a pull request or open
an issue to discuss.
