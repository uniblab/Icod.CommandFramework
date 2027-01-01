# Completion Gate G2 — Icod.CommandFramework extraction

This document records the retained standalone ownership boundary for `Icod.CommandFramework` after the original extraction from `Icod.CoreUtils`.

Version 2.0.0 removed the original migration scaffolding. Version 3.0.0 removes the regular expression engine without type forwarding. See [Upgrading from 2.x](README.md#upgrading-from-2x) for the direct package reference and assembly alias.

## Standalone repository shape

```text
Icod.CommandFramework/
├── Icod.CommandFramework.csproj
├── Icod.CommandFramework.sln
├── LICENSE
├── README.md
├── icon.png
├── src/
└── tests/
    └── CommandFramework.Tests/
        └── Icod.CommandFramework.Tests.csproj
```

The root project deliberately disables default compile items and explicitly compiles `src/**/*.cs`; this allows the package project to live beside the solution while `tests/` remains beneath the repository root.

## Current production ownership boundary

The following source areas remain complete command-neutral framework areas:

- `CommandLine`
- `Delimiters`
- `Diagnostics`
- `IO`
- `Records`
- `Temporary`
- `Text`

The following lower-level areas are also retained:

- `Platform`: cross-platform capability/result contracts, identity services, security-context support, and SELinux integration.
- `FileSystem`: capability and operation contracts together with `Metadata`, `Modes`, `Mutation`, `RecursiveMutation`, `Traversal`, and `TransactionalReplacement`.

These areas belong in the framework because they provide reusable mechanism rather than command-family policy.

## Ownership rule

Command-family and suite-specific policy remains outside `Icod.CommandFramework`. A feature belongs here only when its semantics are command-neutral and independently reusable by unrelated consumers.

The framework owns pathname globbing and text decoding. [Icod.Expressions](https://github.com/uniblab/Icod.Expressions) owns regular expression parsing, matching, tests, and benchmarks. CommandFramework has no dependency on it.

## Tests

`Icod.CommandFramework.Tests` contains tests only for production APIs that remain owned by this repository. Tests under `src` mirror the production subsystem whose behavior they exercise.

The test project references the package project directly and is not packed.

## Namespace and assembly migration

The original extraction normalized the shared source and test namespaces:

- `Icod.CoreUtils.Shared` → `Icod.CommandFramework`
- `Icod.CoreUtils.Shared.Tests` → `Icod.CommandFramework.Tests`
- corresponding `.dll` assembly-name strings

Current production source must not depend on suite-specific libraries such as `Icod.DiffUtils`, `Icod.ProcPs`, or `Icod.LineEditor`.

## Package metadata

The package follows the established `Icod.Path` conventions:

- `net10.0`, C# 13
- `3.0.0`
- LGPL-3.0-or-later
- deterministic builds
- XML documentation
- symbol package (`snupkg`)
- package README and icon
- repository publishing metadata
- dependency on published `Icod.Path` `1.1.0`

## Current development workflow

The one-time importer used to create the standalone repository is no longer part of the current tree. Development now occurs directly in this repository.

Validate changes with the normal solution workflow:

```sh
dotnet restore Icod.CommandFramework.sln
dotnet build Icod.CommandFramework.sln -c Release
dotnet test Icod.CommandFramework.sln -c Release
```
