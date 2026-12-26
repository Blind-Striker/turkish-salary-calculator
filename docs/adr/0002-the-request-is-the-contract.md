# The request record is the contract, builders are sugar

Date: 2026-01-28

A calculation takes one `SalaryCalculationRequest`, which can be built, stored and sent. The fluent entry points only
collect settings and create that request, so `UseGrossToNet.ForYear(2026).Calculate(x)` and `Calculate(request)` give the
same answer. A new optional property on a record breaks nobody; a new method on an interface breaks every implementer.

## Considered options

- **Builder interfaces as the contract.** Rejected: a versioning trap, and nothing to serialize.
- **One request type for each mode.** Tried and dropped: the types differed in one flag.
