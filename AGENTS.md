# DotnetVX — AI Assistant & Contributor Architecture Rules

DotnetVX is a lean Vertical Slice + Clean Architecture (Ports & Adapters) Web API foundation for **.NET 11** (`C# 15`, thin Controllers, EF Core, xUnit, `WebApplicationFactory`, `NetArchTest`).

## Core Architectural Principles

1. **Enforced Layer Boundaries (`NetArchTest.Rules`)**
   - `Core/` (`DotnetVX.Api.Core`): Pure contracts (`IAuthService`), domain entities (`User`, `AuthAccount`), `PagedResult<T>`, `AppException`s, and validated Options. Must NEVER reference `Infrastructure`, `Features`, `Microsoft.EntityFrameworkCore`, or `Microsoft.AspNetCore`.
   - `Infrastructure/` (`DotnetVX.Api.Infrastructure`): EF Core `AppDbContext`, auth/RBAC handlers, `GlobalExceptionHandler`, middleware, and DI extensions. May reference `Core/`, must NEVER reference `Features/`.
   - `Features/<Slice>/`: Isolated vertical business slices (`Auth`, `Users`, etc.). May reference `Core/` and `Infrastructure/`, must NEVER reference another `Features/<OtherSlice>/`.
   - Controllers must NEVER inject `AppDbContext` directly; always delegate to a Feature Service or Core Port.

2. **SOLID, YAGNI & Composition Over Inheritance**
   - Use explicit, thin `[ApiController]` classes with plural resource routes (`/api/users`, `/api/users/{id}`, `/api/users/{id}/activate`).
   - Do NOT introduce generic `BaseCrudController<T>`, `BaseRepository<T>`, MediatR, or AutoMapper. Share cross-cutting logic via extension methods (like `ToPagedResultAsync()`) and pure static mappers (`ToDto()`).
   - Throw `AppException` subclasses (`NotFoundException`, `ConflictException`, `UnauthorizedException`, `DomainValidationException`) from services—let `GlobalExceptionHandler` translate them to RFC 9457 `ProblemDetails`.

3. **Data Access & Auth**
   - Use EF Core LINQ (`AsNoTracking()` for reads) for standard CRUD, and `Database.SqlQueryRaw<T>` (or Dapper) inside feature services for reporting / stored-procedure queries.
   - Always go through `IAuthService` + `[RequirePermission("...")]` + `IClaimsTransformation` so auth providers (JWT, Entra ID, OIDC) remain swappable.

4. **Verification**
   - Every change must pass `dotnet format --verify-no-changes`, `dotnet build` (`TreatWarningsAsErrors` enabled), and `dotnet test` (Architecture + Unit + Integration tests).
