<!--
Thank you for contributing to the Turkish Salary Calculator for .NET!
Please fill out this template to help us review your pull request.
-->

## 📝 Description

**What does this PR do?**
Provide a clear and concise description of the changes.

**Related Issue(s):**

- Fixes #(issue number)
- Closes #(issue number)
- Related to #(issue number)

## 🔄 Type of Change

- [ ] 🐛 Bug fix (non-breaking change that fixes an issue)
- [ ] ✨ New feature (non-breaking change that adds functionality)
- [ ] 💥 Breaking change (fix or feature that would cause existing functionality to not work as expected)
- [ ] 📚 Documentation update
- [ ] 🧹 Code cleanup/refactoring
- [ ] ⚡ Performance improvement
- [ ] 🧪 Test improvements
- [ ] 🔧 Build, CI, or tooling

## 🎯 Amounts & API Surface

- [ ] No amount changes
- [ ] An amount changes, and the law, communiqué or calculator behind it is named below and in a test
- [ ] No change to the public API surface
- [ ] Public API changed **deliberately**: `Snapshots/PublicApi.verified.txt` is updated in this PR, and the README and `CHANGELOG.md` say so
- [ ] Nothing under `external/` was hand-edited

## 🧪 Testing

**How has this been tested?**

- [ ] The live comparison with the Angular project
- [ ] The native AOT program
- [ ] Playground example run (specify API or terminal)

**New tests:**
Name each new test and the defect that only it catches, or write "none" and how the change was proven.
See [`testing.md` §1](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/docs/engineering/testing.md#1-a-test-protects-the-product).

**Test Environment:**

- Target frameworks tested:
- Operating systems:

## ✅ Completion Gate

Run from the repository root — see [`docs/engineering/quality-gates.md`](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/docs/engineering/quality-gates.md#completion-gate):

- [ ] The local check in `quality-gates.md` passes, or the documented exemption applies

## 📚 Documentation

- [ ] Code is self-documenting with clear naming
- [ ] XML documentation comments added/updated for public APIs
- [ ] `README.md` updated (if needed)
- [ ] `CHANGELOG.md` entry added for user-facing changes
- [ ] Breaking changes documented with impact and migration path

## ✅ Code Quality Checklist

- [ ] Code follows the project's coding standards
- [ ] No new analyzer warnings; any new suppression follows the policy in [`docs/engineering/slop-review.md`](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/docs/engineering/slop-review.md#suppression-policy) and is named below
- [ ] The change passes the slop rubric in the same file
- [ ] No tests skipped, weakened, or deleted to make the suite pass
- [ ] Branch is up to date with the target branch, no merge conflicts
- [ ] Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/) and carry **no AI-attribution trailers**

## 🔍 Additional Notes

**Breaking Changes:**
If this is a breaking change, describe the impact and the migration path for users.

**Performance Impact:**
Describe any performance implications. If this is a performance change, attach the benchmark
evidence rather than an estimate.

**Dependencies:**
List any new dependencies or version changes.

## 🎯 Reviewer Focus Areas

**Please pay special attention to:**

- [ ] Correctness against the law
- [ ] Public API compatibility
- [ ] Every target framework, and native AOT
- [ ] Refusals: an input that must not give an amount
- [ ] Security implications (parameter files, the build and release workflows)
- [ ] Tests: a real defect that nothing catches, such as a refusal path, or a new test that protects nothing
- [ ] Documentation, comments and ADRs: which sentence promises more than the code does?

## 📸 Examples

If applicable, show the change in action.

```csharp
// Example usage
```

---

By submitting this pull request, I confirm that:

- [ ] I have read and agree to the project's [Code of Conduct](https://github.com/Blind-Striker/turkish-salary-calculator/blob/master/CODE_OF_CONDUCT.md)
