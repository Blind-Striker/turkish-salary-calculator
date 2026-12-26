# Employee type, disability degree and education type are open values, not enums

Date: 2026-01-28

The law adds employee types, and a customer can need one before the library knows it. So the identifiers are small
`readonly record struct` values with named members and a `FromId` door, and the rules of a type live in the parameters,
not in the identifier. An enum would make every new value a breaking change and could not carry a customer's own type.

The identifier says nothing about its rules on purpose: a helper such as `IsRnDType` would lie for a custom type. Ask the
constants provider or the capabilities.
