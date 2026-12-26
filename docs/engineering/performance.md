# Performance

Date: 2026-12-26

What a calculation costs, before and after each change that was about speed or memory. How to measure is in
[Quality gates](quality-gates.md#performance); the bytes of today are in `allocation-baseline.tsv`.

"Standard" is the simplest employee. "Researcher" is a disabled R&D employee of law 5746 with the employer discount, the one with
the most rules.

## The first version and today

Version `f6e7ef6` (February 2026) and the predicted search (December 2026). BenchmarkDotNet, median of 15 runs, .NET 10.0.16, AMD
EPYC-Rome with 4 cores, one after the other on the same quiet machine.

| One year, 2026 | Time | | Memory | |
|---|---:|---:|---:|---:|
| Researcher(Mode=GrossToNet) | 130.3 µs → 39.5 µs | -70 % | 37,744 B → 5,760 B | -85 % |
| Researcher(Mode=NetToGross) | 2,567.1 µs → 194.1 µs | -92 % | 475,992 B → 5,824 B | -99 % |
| Researcher(Mode=TotalToGross) | 2,370.2 µs → 344.0 µs | -85 % | 433,632 B → 5,760 B | -99 % |
| Standard(Mode=GrossToNet) | 108.3 µs → 29.5 µs | -73 % | 37,824 B → 5,760 B | -85 % |
| Standard(Mode=NetToGross) | 1,859.3 µs → 165.6 µs | -91 % | 453,736 B → 5,760 B | -99 % |
| Standard(Mode=TotalToGross) | 2,118.3 µs → 154.1 µs | -93 % | 440,064 B → 5,760 B | -99 % |

The time went into about thirty trials for each month that a net wage or a total cost needs, and the memory into the objects that
each trial made. Today a trial makes none ([ADR-0008](../adr/0008-allocate-only-the-result.md)), and an estimate saves two of three
trials.

What is left is the answer itself: twelve months of about 400 bytes, the year, and the brackets that the months share.

## Parameters as one object

`SalaryParameters` replaced the providers in December 2026 ([ADR-0010](../adr/0010-one-validated-snapshot-of-parameters.md)).
Bytes on .NET 10; .NET 11 differs by less than 20.

| | Before | After |
|---|---:|---:|
| One year | 5,760 | 5,776 |
| Create a calculator | 136 | 56 |
| Create one from two files, now with every value checked | 214,225 | 79,514 |
| Create one with a year of your own on top | – | 352 |
| Read the revision of your own parameters, once for each object | – | 18,793 |

The time of one year, old and new in turn in 20 processes each, standard employee, median:

| | .NET 10 | .NET 11 |
|---|---:|---:|
| Gross to net | 27.2 µs → 28.0 µs | 26.7 µs → 26.9 µs |
| Net to gross | 176.6 µs → 181.1 µs | 163.0 µs → 165.4 µs |

On .NET 10 the new version was slower in 15 of 20 rounds, by less than 3 %. On .NET 11 the difference is within the noise. Two
runs of the same code differ by up to 4 % here, and a single run of the benchmarks showed differences of up to 14 % that this
comparison did not confirm.

## Version 0.1.0

The whole suite once, at commit `a0fd397`, on the same kind of machine as above. The next release is compared with this. The code of
a calculation did not become faster since the tables above; the machine was quieter.

| | .NET 10 | .NET 11 | Bytes |
|---|---:|---:|---:|
| Standard, gross to net | 22.5 µs | 22.0 µs | 5,776 |
| Standard, net to gross | 138.6 µs | 130.9 µs | 5,776 |
| Standard, total to gross | 130.1 µs | 118.5 µs | 5,776 |
| Researcher, gross to net | 31.8 µs | 30.1 µs | 5,776 |
| Researcher, net to gross | 160.2 µs | 154.5 µs | 5,840 |
| Researcher, total to gross | 296.6 µs | 261.3 µs | 5,776 |
| A year through the fluent calls | 23.6 µs | 24.0 µs | 6,288 |

## What does not help

- **SIMD.** No processor has vector instructions for `decimal`, and `double` loses the kuruş.
- **Pooling, or memory that the caller lends.** It would change how the library is used, for 6 KB.
- **A narrower first range for the search.** It ends on another midpoint, so thousands of results move in the last digits.
