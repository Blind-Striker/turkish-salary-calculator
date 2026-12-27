# The law decides, and Angular is the reference for the port

Date: 2026-12-27

The calculation is a port of [maas-hesaplama](https://github.com/nuryagdym/maas-hesaplama), and for a long time its
output was the definition of correct. Comparing with public calculators and with the law showed that the original has
faults of its own: one employer premium rate for every year, and a minimum wage exemption that disability and retirement
reduced. So the law is the source of truth, and the Angular output is evidence that the port kept its behaviour.

## Consequences

- The recorded Angular outputs stay in the default test run. A difference is allowed only where a rule of the law
  explains it, and the test names that rule.
- The reference is frozen at the revision named in [the notices](../../THIRD-PARTY-NOTICES.md). Running that same
  revision on every change required a separate checkout and a second set of inputs that could drift from the recording.
  We give up testing the upstream process and generating new scenarios against it. New payroll rules and years need
  independent evidence.
- Public calculators ([Verginet](https://www.verginet.net/maas-hesaplama.aspx) first) are a second witness. They have
  faults too: Verginet's results for 2017 use a wrong ceiling. Nobody calls a result wrong before comparing with them.
- "Same input, same output" is the contract with the original. Its structure is not.
