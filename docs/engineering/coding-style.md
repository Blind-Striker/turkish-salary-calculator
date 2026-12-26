# Coding style

Date: 2026-12-26

How hand-written code is shaped here. `.editorconfig` and the analyzers own formatting and everything they can see; this
page owns the rest. It follows the coding style of
[opencode-sdk-dotnet](https://github.com/opencode-dotnet/opencode-sdk-dotnet).

## The central rule

**A private method is for local mechanics and for telling the story. Code that carries a rule, an algorithm or a concept
that deserves a name becomes a type of its own.**

Extract when you see one of these:

1. private methods that call each other in chains;
2. a private method with a business rule or a branching algorithm;
3. five or more parameters: the list is a type asking to exist;
4. a method that changes three or more fields;
5. the wish to test a private method;
6. a private method called `Process`, `Handle`, `Do` or `Run`.

Name the concept, not the mechanism. A type is a unit of meaning, not a box for static steps.

## Formulas

- A formula of the law is a pure static method: values in, value out, no state and no input or output.
- It is written in the order of the law, with the names of `GLOSSARY.md`, so that a payroll expert can read it. Do not
  reorder or simplify an expression while you move it: the last digits of a `decimal` depend on the order.
- Amounts and rates are `decimal`. `double` never touches money.
- Amounts are not rounded inside the calculation. The caller rounds for display.

## Speed and memory

The goal is in [ADR-0008](../adr/0008-allocate-only-the-result.md): the result, and little else.

- On the path of the search: no LINQ, no closures, no collections, no boxing. `readonly struct` values passed by `in`.
- Elsewhere, write the clearest code. A claim about speed needs a benchmark.
- C# 15 is used where it says something better. A `union` over value types boxes, so it stays off the search path.

## Types

- `sealed` unless something derives from it. Records for data, `readonly record struct` for small values.
- Returned data is immutable. Collections leave as `IReadOnlyList<T>`.
- An interface exists where a caller or a test really substitutes something. One implementation that nobody replaces
  needs no interface.
- No tuples across types. Values that travel together are a record.
- Guard the arguments of public members with the `ThrowIf…` helpers. Inside, trust the nullable annotations.
- JSON goes through a source-generated context, always.

## Errors

- Wrong input is a `Result` failure with a code; it never throws ([ADR-0003](../adr/0003-results-instead-of-exceptions.md)).
- Do not catch what you cannot handle, and never turn a fault into a plausible number.
- Numbers in messages use the invariant culture: on a Turkish machine `1.5` would print as `1,5`.

## Comments

- A comment says why, in the present tense. It does not repeat the code or tell its history.
- Public members carry XML documentation that says what a payroll developer needs: the unit, the period, the law.
