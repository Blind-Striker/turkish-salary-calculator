# Contributing

Bug reports, corrections and pull requests are welcome, in English or Turkish. For more than a small fix, open an issue
first, so that the approach is agreed before you spend the time.

## An amount looks wrong

This is the most useful report. Use the issue form and give the input, the amount you expected, and where it comes from: a
law, a communiqué, a circular or another calculator.

## A code change

1. Install the .NET SDK that `global.json` names, the .NET 10 runtime, and [Bun](https://bun.sh/) for the copy detector.
2. Prepare the clone:

   ```bash
   dotnet tool restore
   (cd tools/jscpd && bun install --frozen-lockfile --ignore-scripts)
   ```

3. Change one thing, and prove it ([testing](docs/engineering/testing.md)).
4. Run [the check](docs/engineering/quality-gates.md#the-check). Every analyzer warning is an error: correct the code, do
   not switch the rule off. If a rule is wrong for valid code, say so in the pull request.
5. Update the document that your change makes untrue, and add a line under `Unreleased` in `CHANGELOG.md` when a user can
   see the change.
6. Open the pull request against `master`. Commits follow [Conventional Commits](https://www.conventionalcommits.org/).

Use the tools you like, AI tools included. Read your change yourself before you submit it. Commits carry no attribution to
a tool.

[AGENTS.md](AGENTS.md) leads to the page for each kind of work.

## License

The project has no license file yet ([why](docs/adr/0009-no-package-before-the-license.md)). By opening a pull request you
agree that your contribution may be published under the MIT License.
