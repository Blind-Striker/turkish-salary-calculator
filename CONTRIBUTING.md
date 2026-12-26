# Contributing to the Turkish Salary Calculator for .NET

Bug reports, documentation fixes, ideas and pull requests are welcome, in English or Turkish. A small fix needs no
agreement in advance.

You can contribute with Git and the .NET tools below. Whatever tools you use, AI tools included,
review your changes yourself before you submit them, and be ready to explain them.

## An amount looks wrong

This is the most useful report, and it needs no code. Use the
[wrong-amount form](https://github.com/Blind-Striker/turkish-salary-calculator/issues/new?template=wrong_amount.yml) and give the input,
the amount you expected, and where it comes from: a law, a communiqué, a circular or another calculator.

## A small pull request

1. **Branch, or edit on GitHub.** Fork the repository and create a branch:

   ```bash
   git checkout -b fix/short-description
   ```

   For a documentation fix, you can also edit the file on GitHub, which creates the fork and the
   branch for you.
2. **Change one thing.** A pull request that does one thing is reviewed sooner.
3. **Run the check that applies.**
   - A change to only Markdown files or `LICENSE` needs no local check. `README.md` is the exception: a test compares its
     examples, so run `dotnet test -c Release`.
   - Any other change needs the local check: see [Build and test](#build-and-test).
4. **Open the pull request against `master`.** Fill in the
   [pull request template](.github/PULL_REQUEST_TEMPLATE.md): what changed and why, the linked issue, and
   what you ran. Commit messages follow the rules under [Commits](#commits).

Then:

- **CI.** Your pull request shows the required `CI result` check. It runs on
  Windows, Linux and macOS.
  CI compiles the C# examples in the README, so when you change one, CI
  tells you whether it still builds.
- **Review.** The maintainer reviews the change. We aim to respond within 48 hours.
- **Merge.** When its `CI result` check is green, the maintainer merges it.
  The change is complete when the CI run of the merge commit on
  `master` is green.

For anything larger than a small fix, open an issue first, so that the approach is agreed before
you spend the time. Issues with the
[`good first issue`](https://github.com/Blind-Striker/turkish-salary-calculator/labels/good%20first%20issue)
label, when there are any, are small, self-contained, and do not require knowing the law to
start.

The issue list holds work that a person outside the project can act on or follow. The maintainer's
own backlog is in [the roadmap](docs/ROADMAP.md).

To ask a question, report a bug or propose a feature, see [SUPPORT.md](.github/SUPPORT.md). To report a
vulnerability, follow [SECURITY.md](.github/SECURITY.md); never open a public issue for one.

## Set up for a code change

You need:

- the .NET SDK that [`global.json`](global.json) pins, and the latest .NET 10 runtime patch for
  the `net10.0` tests (the .NET 10 SDK carries it);
- [Bun](https://bun.sh/), for the clone detector and for the comparison with the Angular project;
- Git.

In your clone:

```bash
git clone --recurse-submodules https://github.com/YOUR-USERNAME/turkish-salary-calculator.git
cd turkish-salary-calculator
dotnet tool restore
cd tools/jscpd
bun install --frozen-lockfile --ignore-scripts
cd ../..
```

`dotnet tool restore` installs the repository's local tools, and `bun install` installs the clone detector. If you cloned
without `--recurse-submodules`, everything works except the live comparison; for that, run
`git submodule update --init`.

`external/` holds a read-only upstream checkout. Never edit it by hand.

## Build and test

Build, then run the tests you are working on. This runs every test class whose name contains
`Validation`:

```bash
dotnet build --configuration Release
dotnet test --project "$PWD/tests/Turkish.HRSolutions.SalaryCalculator.Tests/Turkish.HRSolutions.SalaryCalculator.Tests.csproj" --configuration Release --no-build -- --treenode-filter "/*/*/*Validation*/*"
```

The tests use [TUnit](https://tunit.dev/) on Microsoft.Testing.Platform.

**Before you open a pull request for a code change, run the local check.**
[Completion gate](docs/engineering/quality-gates.md#completion-gate) lists its steps and their
commands. It also says which extra steps a change to the calculation, to JSON or to
the public API needs. Run it on a machine that is doing nothing else, because another build can turn a measurement red.

The local check is not the verdict: CI is.

## What the analyzers ask of you

Every compiler and analyzer warning is an error, so the first build of new code can fail. A
diagnostic names the rule id and what the rule wants. Example diagnostic:

```text
error CA2007: Consider calling ConfigureAwait on the awaited task
```

| Rule id | What it asks |
|---|---|
| `CA2007`, `MA0004`, `VSTHRD111` | Product code awaits with `ConfigureAwait(false)`. Tests are exempt. |
| `CS1591` | A public type or member in product code has an XML documentation comment. Tests are exempt. |
| `RS0030` | The code calls a banned API. The message names the reason or the replacement. [`BannedSymbols.txt`](BannedSymbols.txt) and [`BannedSymbols.Clock.txt`](BannedSymbols.Clock.txt) hold the lists: for example, the library never asks for today's date, because the caller names the year, so `DateTime.UtcNow` is banned there. |
| A formatting difference from `dotnet format` | Run the same command without `--verify-no-changes` to apply the fix. |

Other ids come from the .NET SDK's analyzers (`CA`, `IDE`), Meziantou (`MA`), Roslynator (`RCS`),
Sonar (`S`), Visual Studio Threading (`VSTHRD`), and the System.IO.Abstractions analyzers. Tools and tests reach the
file system through an injected `IFileSystem`,
not through `File`, `Directory` or `Path` directly; the native AOT program is the exception.

When a rule fires:

1. **Fix the code.** The message nearly always says how.
2. **If the rule is wrong for valid code, say so** in your issue or pull request, with the rule id
   and a small example. The maintainer decides. The answer is a narrow exception for that one rule
   that names its reason.
3. **Do not silence the rule yourself.** A suppression of any kind (`#pragma warning disable`,
   `[SuppressMessage]`, `<NoWarn>`, an `.editorconfig` severity) needs the maintainer's approval
   and is named in the pull request description. A test counts every suppression in the
   repository, so one that is not recorded fails that test.

Two failures that are not analyzers:

- **The public API test.** A reviewed snapshot holds the public API. A deliberate change updates
  `tests/Turkish.HRSolutions.SalaryCalculator.Tests/Snapshots/PublicApi.verified.txt` in the same commit. An accidental change
  fails the tests.
- **A target that does not compile.** The package targets `netstandard2.0`, `net472`, `net10.0`
  and `net11.0`. Code must build on every one of them. The `net472` tests run only on Windows, so
  on Linux or macOS your pull request's CI is the first place that runs them.

A trim or native AOT warning (`IL2xxx`, `IL3xxx`) is never suppressed: annotate the type or remove the reflection.

## What slopwatch asks of you

Slopwatch is a .NET tool that [`dotnet-tools.json`](dotnet-tools.json) pins. It is the first
step of the local check, and CI runs it on every change. It looks for shortcuts that make a
build or a test pass without fixing the cause. Its rules include:

- an empty `catch` block (`SW003`);
- an arbitrary delay in a test (`SW004`);
- a warning that a project file switches off (`SW005`).

It applies to every change, whoever or whatever wrote it. If it flags your change, fix the cause it
names. Where the flagged code is right, such as cleanup after the outcome is already decided, the
code carries `[SlopwatchSuppress("SW003", "…")]` with a reason that says where the failure is
observed. That is a suppression, so it needs the maintainer's approval like any other.
[`docs/engineering/slop-review.md`](docs/engineering/slop-review.md#suppression-policy) owns the
policy.

## Rules for every change

- **A changed amount has a source.** Name the law, the communiqué or the calculator in the pull request and in the test.
- **A behaviour change is proven.**
  [Testing style](docs/engineering/testing.md#1-a-test-protects-the-product) says when the
  proof stays as a test, and has the conventions. No test is skipped, weakened or deleted to make
  the tests pass.
- **A change that a consumer can see** updates the README section that describes it, and
  adds an entry under `[Unreleased]` in `CHANGELOG.md`, in the same pull request.
- **Follow the code around your change.** [Coding style](docs/engineering/coding-style.md) has
  the rules for code.
- **Keep scratch files** under the gitignored `.scratchpad/` folder.

## Commits

- Use [Conventional Commits](https://www.conventionalcommits.org/): `feat`, `fix`, `perf`, `docs`,
  `test`, `refactor`, `build`, `ci` or `chore`. For example:
  `fix: end the hiring incentives in December 2022`.
- Commit messages and pull request descriptions carry no AI-attribution trailers: no co-author
  line for a tool, no session link, no "generated with" note.
- Never put `[skip ci]` in a commit. The required check would not report, and the pull request
  could not merge.

## License and conduct

By submitting a pull request, you agree to license your contribution under the
[MIT License](LICENSE), the same terms as the rest of the project. There is no separate CLA.
Everyone who takes part follows the [Code of Conduct](CODE_OF_CONDUCT.md).
Contributors appear on the
[Contributors](https://github.com/Blind-Striker/turkish-salary-calculator/graphs/contributors) page,
and the release notes name significant contributions.
