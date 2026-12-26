# Parameters are one immutable object that is checked when it is made

Date: 2026-12-26

A calculator took its wages and rates from two interfaces, and three more interfaces chose the implementations. That let wrong
data through: a premium rate of 14 instead of 0.14 gave a net wage of minus 780,804 TRY, a year without a disability deduction gave
none, and a source that changed during a calculation mixed two years. So `SalaryParameters` replaces all five interfaces. Files, texts,
objects and the embedded data end in the same check, and a calculation reads an object that cannot change.

## Considered options

- **Keep the interfaces and check what they return.** Less change, but a source could still answer differently at the second
  question, an implementation had thirteen members, and after the first release the interfaces could not change any more.
- **Default members in the interfaces.** .NET Standard 2.0 cannot have them.
- **A dictionary for each lookup.** It costs more to build than it saves: the longest list that ships has twelve entries, and a scoped source
  builds the object for each web request.

## Consequences

- Reloading a file means making a new object and a new calculator. Nothing watches a file.
- The premium of the employee and the stamp tax are one number for all years. A change needs a new version of the file format,
  which the version in the files makes possible.
