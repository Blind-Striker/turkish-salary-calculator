# The request record is the contract, builders are sugar

Date: 2026-12-26

A calculation takes one `SalaryCalculationRequest`, plain data that a caller can build and use again. The fluent
entry points only collect settings and create that request, so `UseGrossToNet().ForYear(2026).Calculate(x)` and
`Calculate(request)` give the same answer. A new method on an interface breaks
every implementer; a new `init` property on the record breaks nobody. After the first release a new setting is therefore an
`init` property in the body and not another constructor parameter, which would break compiled callers.

The fluent steps are immutable structs, `YearStep<TDirection>` and `Calculation<TDirection>`. A builder that changed itself kept the
settings of the calculation before when it was used twice, without a warning. The price is that a step whose result nobody uses is
lost; `[Pure]` on every step lets an analyzer say so.

The entry points are extension methods. As extension properties they read a little shorter, but only C# 14 and later can call an
extension property by its name, and Visual Basic and the C# 7.3 of a .NET Framework project cannot.

## Considered options

- **Extension properties and methods with the same name,** so that every compiler finds one of them. Tried and dropped: C# 14 calls the
  property form ambiguous.
- **Builder interfaces as the contract.** Rejected: a versioning trap.
- **Immutable classes for the steps.** Rejected: a chain allocates 64 to 256 bytes, the structs none.
- **A public union for the direction or the settings.** Rejected: its `default` is empty, older C# cannot use it, and on .NET 10 it is
  read from JSON as empty without an error.
- **One request type for each mode.** Tried and dropped: the types differed in one flag.
