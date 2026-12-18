# ADR-003: Ports & Adapters Without MediatR or AutoMapper Overhead

- **Status:** Accepted
- **Date:** 2026-12-18

## Context

Many `.NET` templates bake in MediatR, AutoMapper, and speculative unused ports (`IEmailService`, `ICacheService`, `IStorageService`) before any real feature needs them, adding indirection, reflection overhead, and third-party dependency coupling.

## Decision

Apply **YAGNI + Ports & Adapters**:
1. Inject cohesive Feature Services directly into thin Controllers—no mediator indirection.
2. Use pure static extension methods (`user.ToDto()`) for DTO mapping—compile-time safe, fast, and F12-traceable.
3. Introduce Ports (`IAuthService`, `IClaimsTransformation`) only where real swappability is exercised today, keeping external provider recipes documented in `docs/adapters.md`.

## Consequences

- Minimal NuGet footprint and straightforward debugging.
- Easy to swap JWT for Microsoft Entra ID / OIDC or SQLite for PostgreSQL / SQL Server without touching feature logic.
