# A calculation returns a result, with warnings beside errors

Date: 2026-01-28

Wrong input is expected in payroll, and a caller wants to see every mistake at once. So `Calculate` returns a
`Result<T>` with all errors, and never throws for input. A setting that has no effect, such as an allowance for 2026, is
a warning: the calculation goes on without it. A setting that would make the amounts wrong is an error.

Wrong configuration is different: it is a mistake of the program, so creating a calculator with unusable parameters
throws `SalaryCalculatorConfigurationException` at once. The embedded parameters are checked in the same way as custom
ones, because a release can break them too.
