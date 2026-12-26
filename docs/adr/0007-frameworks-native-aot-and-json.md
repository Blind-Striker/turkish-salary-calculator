# .NET 10, .NET 11 and .NET Framework 4.7.2, native AOT, and only source-generated JSON

Date: 2026-12-26

The library builds for `netstandard2.0`, `net472`, `net10.0` and `net11.0`: every modern .NET version that Microsoft supports, plus
.NET Framework 4.7.2. A user of the older targets gets the same public API and the same amounts. On modern .NET the library works as
native AOT. JSON never uses reflection: it goes through `System.Text.Json` source generation, and the build fails on a call that would
need reflection.

`netstandard2.0` is a compatibility asset, not a supported runtime of its own: a project on another runtime, such as .NET 8, can
install it, but support and testing cover the other three targets only. The `net472` tests, which run on Windows, stand in for it.

The downlevel tax is paid with [Polyfill](https://github.com/SimonCropp/Polyfill): source-only and internal, it supplies the
compiler attributes that C# 15 needs and many newer APIs.

## Considered options

- **Only .NET 10 and .NET 11.** Rejected on 26 December 2026. It was the first decision, because older targets were expected to cost a
  second code path for every modern API. Tried, they cost one file in the library.
- **Polyfill on every target,** as its author and opencode-sdk-dotnet do. Rejected: the library for .NET 10 grew from 326 to 458 KB and
  gained nothing. The price is that a newer API which Polyfill could bring to .NET 10 is not there.
- **`netstandard2.1`.** Rejected: none of the supported runtimes would get that file.

## Gaps on `net472` and `netstandard2.0`

When an API is missing there, the order is: code that all targets share, then Polyfill, then an `#if` or a file of our own. An `#if`
needs a row in this table, which says what was tried. Every dependency refresh reads the table again
(`../engineering/workflow.md`).

| Gap | Where | What was tried |
|---|---|---|
| `string.Create` with a culture and an interpolated string | `Common/StringCreateExtensions.cs` in the library | Polyfill has the string handler but not this method. `FormattableString.Invariant` in shared code fails MA0111 and S6618 on modern .NET, which gets a faster call |
| `[GeneratedRegex]` | `ReadmeExamplesTests` | Polyfill has no generator. An ordinary `Regex` on every target fails MA0110 on modern .NET |
| `IFile.ReadAllLinesAsync` and `WriteAllTextAsync` | `Support/TextFile.cs` in the tests | Polyfill adds them to `File`, which the tests must not use. Extension methods for `IFile` fail MA0042, because they call their own synchronous counterpart |
| `GC.GetAllocatedBytesForCurrentThread` | `AllocationTests`, which runs on modern .NET only | Nothing replaces it: the bytes of a whole process are not a measure (`../engineering/testing.md`, section 5) |

## Consequences

- Rates are `decimal` from the JSON on. .NET 11 turns the `double` 0.575 into 0.57499…, so a `double` rate would give
  other digits on each framework.
- The older targets depend on `System.Text.Json` and `System.Collections.Immutable`, which modern .NET contains.
- `net472` tests run on Windows only. On Linux and macOS `-p:IncludeNet472Tests=true` compiles them.
