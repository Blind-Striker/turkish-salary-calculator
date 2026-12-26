# A calculation allocates its result and little else

Date: 2026-12-26

Net to gross and total cost to gross search the gross wage: about thirty trials for each month. When each trial created
objects, one year cost about 450 KB. So the calculation of a month is made of `readonly struct` values that live on the
stack, and only the finished month becomes an object. What the caller receives stays immutable.

## Considered options

- **Solve the gross wage in closed form.** Faster, but brackets, ceiling, exemption and incentives make it a second
  implementation of every rule, and results would move within the search tolerance.
- **Pool or cache results.** Rejected: a few kilobytes do not pay for rules about who owns a result.
