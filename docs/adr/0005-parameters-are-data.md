# Rates, brackets and wages are embedded data with a file override

Date: 2026-12-26

Everything that the law changes with time is JSON inside the assembly. What has already changed carries the date from which it applies.
Most users need no setup. A user who needs next year's numbers before the next release puts a file with that year on top of the
embedded ones ([ADR-0010](0010-one-validated-snapshot-of-parameters.md)). Reading files by default would complicate every installation, and code with one constant per rule had already gone
wrong: the employer premium changed three times in sixteen months while the code kept one number.
