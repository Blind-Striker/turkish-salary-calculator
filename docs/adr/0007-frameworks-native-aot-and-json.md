# .NET 10 and .NET 11, native AOT, and only source-generated JSON

Date: 2026-12-26

The library builds for `net10.0` and `net11.0` and works as native AOT. It uses no reflection: JSON goes through
`System.Text.Json` source generation, and the build fails on a call that would need reflection. .NET Framework and
.NET Standard are left out until somebody needs them, because they would cost a second code path for every modern API.

## Consequences

- Rates are `decimal` from the JSON on. .NET 11 turns the `double` 0.575 into 0.57499…, so a `double` rate would give
  other digits on each framework.
