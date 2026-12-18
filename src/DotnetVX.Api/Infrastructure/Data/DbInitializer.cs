using DotnetVX.Api.Core.Config;
using DotnetVX.Api.Core.Entities;
using DotnetVX.Api.Infrastructure.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DotnetVX.Api.Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var appOptions = scope.ServiceProvider.GetRequiredService<IOptions<AppOptions>>().Value;
        var timeProvider = scope.ServiceProvider.GetRequiredService<TimeProvider>();

        var pending = await db.Database.GetPendingMigrationsAsync(ct);
        if (pending.Any())
        {
            await db.Database.MigrateAsync(ct);
        }
        else
        {
            await db.Database.EnsureCreatedAsync(ct);
        }

        if (!appOptions.SeedDemoData)
        {
            return;
        }

        if (!await db.AuthAccounts.AnyAsync(ct))
        {
            db.AuthAccounts.AddRange(
                new AuthAccount
                {
                    Email = "admin@dotnetvx.dev",
                    Name = "Admin Architect",
                    PasswordHash = PasswordHasher.Hash("Password123!"),
                    Role = "admin",
                    IsActive = true,
                },
                new AuthAccount
                {
                    Email = "viewer@dotnetvx.dev",
                    Name = "Viewer User",
                    PasswordHash = PasswordHasher.Hash("Password123!"),
                    Role = "viewer",
                    IsActive = true,
                });
        }

        if (!await db.Users.AnyAsync(ct))
        {
            var now = timeProvider.GetUtcNow();
            db.Users.AddRange(
                new User
                {
                    FirstName = "Ava",
                    LastName = "Sharma",
                    Email = "ava.sharma@dotnetvx.dev",
                    Role = "admin",
                    Department = "Architecture",
                    IsActive = true,
                    CreatedAt = now.AddDays(-120),
                },
                new User
                {
                    FirstName = "Liam",
                    LastName = "Carter",
                    Email = "liam.carter@dotnetvx.dev",
                    Role = "editor",
                    Department = "Platform",
                    IsActive = true,
                    CreatedAt = now.AddDays(-95),
                },
                new User
                {
                    FirstName = "Mia",
                    LastName = "Kowalski",
                    Email = "mia.kowalski@dotnetvx.dev",
                    Role = "viewer",
                    Department = "QA",
                    IsActive = true,
                    CreatedAt = now.AddDays(-64),
                },
                new User
                {
                    FirstName = "Noah",
                    LastName = "Tanaka",
                    Email = "noah.tanaka@dotnetvx.dev",
                    Role = "editor",
                    Department = "Design Systems",
                    IsActive = false,
                    CreatedAt = now.AddDays(-40),
                },
                new User
                {
                    FirstName = "Elena",
                    LastName = "Rostova",
                    Email = "elena.rostova@dotnetvx.dev",
                    Role = "viewer",
                    Department = "Product",
                    IsActive = true,
                    CreatedAt = now.AddDays(-18),
                },
                new User
                {
                    FirstName = "Arjun",
                    LastName = "Mehta",
                    Email = "arjun.mehta@dotnetvx.dev",
                    Role = "admin",
                    Department = "Security",
                    IsActive = true,
                    CreatedAt = now.AddDays(-5),
                });
        }

        await db.SaveChangesAsync(ct);
    }
}
