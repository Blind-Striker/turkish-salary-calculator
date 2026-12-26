# Slop review

Date: 2026-12-26

**Slop** is code, a test, a setting or a sentence that costs more to read and keep than it gives. It compiles and looks
right, and it is removable, unrequested, in the wrong place, or unproven.

Slop is not everything that is long. The formulas are long because the law is, and a table of reference results is worth
its lines. **A review that guts the project has failed as much as one that lets slop in.**

## In code

- a second way to do what the repository or .NET already does
- an interface, factory, option or wrapper that nobody needs yet
- a guard against a case that no caller can produce, or a missing guard at the public door
- a caught error that becomes a default value or a plausible number
- a comment that repeats the code, tells its history, or is no longer true
- code that nothing calls
- a change that the task did not ask for

## In tests

- an expected amount that came from our own output
- a test that was weakened to pass
- a comparison of two paths through the same formula, presented as proof of the amount
- a test that repeats what another one, the compiler or an analyzer catches
- an assertion that prints only `false`

## In documents

- a rule that stands in two places
- a claim about the law without its source
- a sentence that only describes what the code shows

## How to review

- Ask of every new check, test, tool and document: did this happen to us, and is something simpler enough?
- Ask of every change: what can go?
- A finding needs a concrete case: this input leads to that wrong result.
- An independent reviewer reads the code and the task, not the author's conclusion.
- When a kind of slop comes back, look for the sentence that asks for it, here or in a skill, and change that sentence.
