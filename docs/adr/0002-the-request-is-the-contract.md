# The request record is the contract, builders are sugar

Date: 2026-01-28

A calculation takes one `SalaryCalculationRequest`, plain data that a caller can build and use again. The fluent
entry points only collect settings and create that request, so `UseGrossToNet.ForYear(2026).Calculate(x)` and `Calculate(request)` give the
same answer. A new method on an interface breaks
every implementer; a new `init` property on the record breaks nobody. After the first release a new setting is therefore an
`init` property in the body and not another constructor parameter, which would break compiled callers.

## Considered options

- **Builder interfaces as the contract.** Rejected: a versioning trap.
- **One request type for each mode.** Tried and dropped: the types differed in one flag.
