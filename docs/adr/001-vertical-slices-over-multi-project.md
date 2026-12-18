# ADR-001: Vertical Slices Inside a 2-Project Solution Over Multi-Project Layering

- **Status:** Accepted
- **Date:** 2026-12-18

## Context

Enterprise `.NET` solutions frequently split a single deployable API across 4–6 `.csproj` projects (`Api`, `Application`, `Service`, `Repository`, `Domain`, `Database`). While intended to enforce separation of concerns, in practice it introduces heavy ceremony whenever adding a field or endpoint.

## Decision

Keep a clean 2-project solution (`DotnetVX.Api` + `DotnetVX.Tests`), organizing `DotnetVX.Api` into `Core/`, `Infrastructure/`, and `Features/<Slice>/`, and enforce dependency boundaries automatically using `NetArchTest.Rules` in CI.

## Consequences

- Zero multi-project hopping when building vertical features.
- Architectural boundaries (`Core` isolation, `Infrastructure` independence from `Features`, cross-slice isolation) are still machine-verified on every `dotnet test` run.
- If a system later grows to multiple deployables or microservices, `Core/` can be extracted into its own `.csproj` assembly cleanly because its dependencies are already pure.
