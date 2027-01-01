# Icod.CommandFramework tests

`Icod.CommandFramework.Tests` verifies only APIs and mechanisms that remain
owned by `Icod.CommandFramework`.

The assembly boundary test checks that CommandFramework neither defines nor
forwards the former regular expression types and has no assembly reference to
`Icod.Expressions`. Engine tests live in [Icod.Expressions](https://github.com/uniblab/Icod.Expressions/tree/main/tests).

## Layout

Tests under `src` mirror the production subsystem that owns the behavior being
tested. New tests should be placed under the corresponding subsystem directory
rather than at the test-project root.

Release builds treat warnings as errors except for the repository's explicit
documentation-warning exemption.
