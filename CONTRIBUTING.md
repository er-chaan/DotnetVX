# Contributing to DotnetVX

Thank you for helping keep DotnetVX lean, modern, and production-ready.

## Local Setup

```bash
dotnet restore
dotnet run --project src/DotnetVX.Api
```

## Quality Gates

Before opening a pull request, ensure formatting, analyzers, and all tests pass:

```bash
dotnet format --verify-no-changes
dotnet build --configuration Release
dotnet test --configuration Release
```

## Architecture Rules

- Follow `AGENTS.md` and keep `Core/` free of EF Core and ASP.NET infrastructure dependencies.
- Keep Controllers thin (`[ApiController]`) and never inject `AppDbContext` directly into a Controller.
- Avoid MediatR, AutoMapper, or generic `BaseCrudController` / `BaseRepository<T>` inheritance wrappers.
- Add `WebApplicationFactory` integration tests and `NetArchTest` coverage for new slices.
