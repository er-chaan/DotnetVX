# DotnetVX

[![CI](https://github.com/er-chaan/DotnetVX/actions/workflows/ci.yml/badge.svg)](https://github.com/er-chaan/DotnetVX/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

**Lean Vertical Slice + Clean Architecture (Ports & Adapters) Web API foundation for .NET 11.**

Built to deliver enterprise-grade discipline (strict boundaries, RBAC permissions, RFC 9457 `ProblemDetails`, health checks, Docker, integration tests) without 5-project ceremony, MediatR/AutoMapper indirection, or `BaseCrudController` inheritance traps.

Pairs seamlessly with **[AngularVX](https://github.com/er-chaan/AngularVX)** or works standalone with any frontend or mobile client.

---

## Why DotnetVX?

Many `.NET` starters either dump 5+ projects and dozens of infrastructure packages before your first endpoint, or wrap EF Core in leaky `BaseRepository<T>` and `BaseCrudController<T>` hierarchies.

DotnetVX focuses on **restraint, clarity, and enforced boundaries**:

- **2-Project Layout (`DotnetVX.Api` + `DotnetVX.Tests`):** Clean `Core/`, `Infrastructure/`, and `Features/` folders inside one fast API project—no multi-project hopping.
- **Architecture Enforced in CI (`NetArchTest`):** Automated tests fail `dotnet test` if `Core/` references EF Core or `Infrastructure/`, if `Infrastructure/` references `Features/`, if slices cross-depend, or if Controllers inject `AppDbContext` directly.
- **Thin Explicit Controllers + Composition:** Plural REST routes (`/api/users`, `/api/users/{id}`, `/api/users/{id}/activate`), `[EndpointSummary]` OpenAPI metadata, and reusable `ToPagedResultAsync()` extensions instead of rigid CRUD base classes.
- **Universal Auth & RBAC (`IAuthService` + `IClaimsTransformation`):** Ships with working JWT + refresh-token rotation and `[RequirePermission("users:write")]` policies—ready to adapt to Microsoft Entra ID or OIDC.
- **EF Core + Raw SQL / Stored Procedure Pattern:** Uses EF Core SQLite out of the box (zero Docker needed locally) alongside a `SqlQueryRaw` summary endpoint showing clean reporting queries.
- **Production Essentials Built-In:** `IExceptionHandler` → RFC 9457 `ProblemDetails`, `CorrelationIdMiddleware`, validated `IOptions<T>` (`ValidateOnStart()`), `/health/live` & `/health/ready`, Rate Limiting, OpenAPI + Scalar UI, and a multi-stage `Dockerfile`.

---

## Architecture & Dependency Rules

```mermaid
flowchart LR
  Program["Program.cs (Composition Root)"] --> Features["Features/<Slice>/ (Controllers, Services, DTOs, Mappers)"]
  Program --> Infra["Infrastructure/ (EF Core, JWT, Claims, ProblemDetails)"]
  Features --> Infra
  Features --> Core["Core/ (Ports, Pure Entities, Options, Contracts)"]
  Infra --> Core
```

| Layer | Can Depend On | Never Depends On |
| :--- | :--- | :--- |
| `Core/` | .NET BCL only | `Infrastructure/`, `Features/`, EF Core, ASP.NET |
| `Infrastructure/` | `Core/` | `Features/` |
| `Features/<Slice>/` | `Core/`, `Infrastructure/`, own slice | Other `Features/*` slices |
| `Controllers` | Feature Services / `IAuthService` | `AppDbContext` directly |

---

## Quick Start (60 Seconds)

**Prerequisites:** [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) *(or switch `<TargetFramework>` to `net10.0` if your team targets LTS)*

```bash
dotnet restore
dotnet run --project src/DotnetVX.Api
```

- **OpenAPI + Scalar Interactive Docs (Development):** `https://localhost:<port>/scalar/v1` (or `http://localhost:<port>/scalar/v1`)
- **Health Checks:** `/health/live` and `/health/ready`

### Built-in Demo Accounts (Development Seed)

| Role | Email | Password | Permissions |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@dotnetvx.dev` | `Password123!` | `users:read`, `users:write`, `users:delete` |
| **Viewer** | `viewer@dotnetvx.dev` | `Password123!` | `users:read` |

> **Production Note:** Set `Jwt__SigningKey` (32+ characters) via environment variables or secret manager before deploying outside Development.

---

## Key Endpoints

| Method | Route | Purpose |
| :--- | :--- | :--- |
| `POST` | `/api/auth/login` | Issue JWT access token + refresh token |
| `POST` | `/api/auth/refresh` | Rotate refresh token & revoke previous token |
| `POST` | `/api/auth/logout` | Revoke active refresh token |
| `GET` | `/api/auth/me` | Current authenticated user + permissions |
| `GET` | `/api/users` | Paginated + searchable directory (`PagedResult<UserDto>`) |
| `GET` | `/api/users/summary` | Aggregate directory counts via `SqlQueryRaw` |
| `GET` | `/api/users/{id}` | Get user by ID (`404 ProblemDetails` if missing) |
| `POST` | `/api/users` | Create user (`users:write` permission) |
| `PATCH` | `/api/users/{id}` | Update user (`users:write` permission) |
| `POST` | `/api/users/{id}/activate` | Activate user workflow action |
| `POST` | `/api/users/{id}/deactivate` | Deactivate user workflow action |
| `DELETE` | `/api/users/{id}` | Delete user (`users:delete` permission; `403` for Viewer) |

---

## Guides & Architecture Decisions

- [ADR-001: Vertical Slices Inside a 2-Project Solution](docs/adr/001-vertical-slices-over-multi-project.md)
- [ADR-002: Composition Over Generic CRUD Base Classes](docs/adr/002-composition-over-crud-base-classes.md)
- [ADR-003: Ports & Adapters Without MediatR or AutoMapper](docs/adr/003-ports-and-adapters-zero-mediatr.md)
- [Adapters Guide (PostgreSQL, SQL Server, DB-First, Entra ID, Azure Blob, Serilog)](docs/adapters.md)

---

## Verification

```bash
dotnet format --verify-no-changes
dotnet build --configuration Release
dotnet test --configuration Release
```

---

## License

[MIT](LICENSE)
