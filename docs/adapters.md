# Adapting DotnetVX to Production Stacks

DotnetVX ships with zero-Docker defaults (SQLite + local JWT) so anyone can boot it in seconds. Here is how to adapt it to your production environment.

---

## 1. Switching Database Provider (SQLite → PostgreSQL or SQL Server)

1. Install your EF Core provider (`Npgsql.EntityFrameworkCore.PostgreSQL` or `Microsoft.EntityFrameworkCore.SqlServer`).
2. Update `AddInfrastructure` in `src/DotnetVX.Api/Infrastructure/ServiceCollectionExtensions.cs`:

```csharp
services.AddDbContext<AppDbContext>((sp, options) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var connectionString = config.GetConnectionString("DefaultConnection")!;
    options.UseNpgsql(connectionString); // or options.UseSqlServer(connectionString)
});
```

3. Generate migrations for your target provider:

```bash
dotnet ef migrations add InitialCreate --project src/DotnetVX.Api
dotnet ef database update --project src/DotnetVX.Api
```

---

## 2. Database-First & Stored Procedures

If you are integrating an existing enterprise database:

1. Scaffold entities/context into `Infrastructure/Data/`:
   ```bash
   dotnet ef dbcontext scaffold "<ConnectionString>" Microsoft.EntityFrameworkCore.SqlServer \
     --output-dir Infrastructure/Data/Scaffolded --no-onconfiguring
   ```
2. Call Stored Procedures cleanly inside your Feature Service (see `UserService.GetSummaryAsync` for the raw SQL pattern):
   ```csharp
   return await db.Database
       .SqlQuery<UserSummaryDto>($"EXEC dbo.usp_GetUserSummary {department}")
       .ToListAsync(ct);
   ```

---

## 3. Swapping Auth to Microsoft Entra ID (Azure AD) or Keycloak/OIDC

1. Configure `AddJwtBearer` Authority/MetadataAddress for your tenant/realm in `AddApiSecurity()`.
2. Keep `AppClaimsTransformation` (`src/DotnetVX.Api/Infrastructure/Auth/AppClaimsTransformation.cs`)—simply map your Entra App Roles (`roles`) or Group IDs into `RolePermissionCatalog.GetPermissionsForRole(...)`.
3. Controllers using `[RequirePermission("users:write")]` require **zero changes**.

---

## 4. Adding External File Storage (Azure Blob / S3 / SmartFiles) or Serilog

- **Storage:** Add `IFileStoragePort` in `Core/Ports/` (`SaveAsync`, `OpenReadAsync`, `DeleteAsync`) and register your Azure Blob / S3 adapter in `AddInfrastructure()`.
- **Structured Logging / OpenTelemetry:** `CorrelationIdMiddleware` already opens an `ILogger` scope with `CorrelationId`, and `GlobalExceptionHandler` attaches `traceId` + `correlationId` to every `ProblemDetails` response—plug in `Serilog` or `OpenTelemetry.Exporter.*` directly in `Program.cs`.
