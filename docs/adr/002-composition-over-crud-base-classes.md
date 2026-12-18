# ADR-002: Composition Over Generic CRUD Base Classes and Repositories

- **Status:** Accepted
- **Date:** 2026-12-18

## Context

Large back-office `.NET` codebases often inherit `BaseCrudController<T>`, `BaseService<T>`, and `BaseRepository<T>` to generate Swagger endpoints quickly. Over time, diverging permissions, custom validation, partial updates, and projection queries force subclasses to override or disable base methods (violating Liskov Substitution and Interface Segregation), while `BaseRepository<T>` hides EF Core capabilities behind leaky abstractions.

## Decision

Use explicit, thin `[ApiController]` classes and explicit Feature Services per vertical slice, sharing cross-cutting query mechanics via composition helpers (`PageQuery`, `PagedResult<T>`, `PaginationExtensions.ToPagedResultAsync()`). EF Core's `AppDbContext` is used directly as the Unit of Work / Repository for CRUD, paired with `Database.SqlQueryRaw<T>` for reporting/stored-procedure queries.

## Consequences

- Every endpoint declares its own route, `[RequirePermission]` policy, request DTO, and `[ProducesResponseType]` OpenAPI metadata explicitly.
- Zero `NotSupportedException` workarounds or leaky `Expression<Func<T, bool>>` repository abstractions.
