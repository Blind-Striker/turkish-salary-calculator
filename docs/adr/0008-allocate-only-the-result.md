# A calculation allocates its result and little else

Date: 2026-12-26

Net to gross and total cost to gross search the gross wage: about thirty trials for each month. When each trial created
objects, one year cost about 450 KB. So the calculation of a month is made of `readonly struct` values that live on the
stack, and only the finished month becomes an object. What the caller receives stays immutable.

The search still halves a range, and its answer is one of the halves. An estimate along straight lines only predicts how the
steps turn, and two calculations check the prediction: with the rates of the law a higher gross wage never pays or costs less. That
takes about ten trials instead of thirty and changes no digit. With a parameter file in which more gross can mean less net, several
gross wages give the same net, and the search may answer with another one of them than plain halving.

## Considered options

- **Solve the gross wage in closed form.** Fewer trials still, but brackets, ceiling, exemption and incentives make it a second
  implementation of every rule, and results would move within the search tolerance.
- **Pool or cache results.** Rejected: a few kilobytes do not pay for rules about who owns a result.
