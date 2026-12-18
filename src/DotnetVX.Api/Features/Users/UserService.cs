using DotnetVX.Api.Core.Common;
using DotnetVX.Api.Core.Entities;
using DotnetVX.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DotnetVX.Api.Features.Users;

public sealed class UserService(AppDbContext db, TimeProvider timeProvider)
{
    public async Task<PagedResult<UserDto>> ListAsync(PageQuery query, CancellationToken ct = default)
    {
        IQueryable<User> usersQuery = db.Users.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search.Trim()}%";
            usersQuery = usersQuery.Where(u =>
                EF.Functions.Like(u.FirstName, pattern) ||
                EF.Functions.Like(u.LastName, pattern) ||
                EF.Functions.Like(u.Email, pattern) ||
                EF.Functions.Like(u.Department, pattern));
        }

        var asc = string.Equals(query.SortDir, "asc", StringComparison.OrdinalIgnoreCase);
        usersQuery = query.SortBy?.ToLowerInvariant() switch
        {
            "email" => asc ? usersQuery.OrderBy(u => u.Email) : usersQuery.OrderByDescending(u => u.Email),
            "name" => asc ? usersQuery.OrderBy(u => u.FirstName).ThenBy(u => u.LastName) : usersQuery.OrderByDescending(u => u.FirstName).ThenByDescending(u => u.LastName),
            _ => asc ? usersQuery.OrderBy(u => u.Id) : usersQuery.OrderByDescending(u => u.Id),
        };

        var projected = usersQuery.Select(u => u.ToDto());
        return await projected.ToPagedResultAsync(query, ct);
    }

    /// <summary>
    /// Demonstrates raw SQL / stored-procedure-style reporting alongside EF Core LINQ.
    /// </summary>
    public async Task<UserSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        const string sql = """
            SELECT
                COUNT(*) AS TotalUsers,
                COALESCE(SUM(CASE WHEN IsActive = 1 THEN 1 ELSE 0 END), 0) AS ActiveUsers,
                COALESCE(SUM(CASE WHEN IsActive = 0 THEN 1 ELSE 0 END), 0) AS InactiveUsers,
                COALESCE(SUM(CASE WHEN Role = 'admin' THEN 1 ELSE 0 END), 0) AS AdminUsers
            FROM users
            """;

        return await db.Database
            .SqlQueryRaw<UserSummaryDto>(sql)
            .SingleAsync(ct);
    }

    public async Task<UserDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var user = await db.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new NotFoundException($"User {id} was not found.");

        return user.ToDto();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var emailExists = await db.Users.AnyAsync(u => u.Email == normalizedEmail, ct);
        if (emailExists)
        {
            throw new ConflictException($"A user with email '{normalizedEmail}' already exists.");
        }

        var entity = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = normalizedEmail,
            Role = request.Role.Trim().ToLowerInvariant(),
            Department = request.Department.Trim(),
            IsActive = request.IsActive,
            CreatedAt = timeProvider.GetUtcNow(),
        };

        db.Users.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new NotFoundException($"User {id} was not found.");

        var nextEmail = request.Email is not null
            ? request.Email.Trim().ToLowerInvariant()
            : user.Email;

        if (!string.Equals(nextEmail, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            var taken = await db.Users.AnyAsync(u => u.Email == nextEmail && u.Id != id, ct);
            if (taken)
            {
                throw new ConflictException($"A user with email '{nextEmail}' already exists.");
            }
        }

        user.UpdateProfile(
            firstName: request.FirstName ?? user.FirstName,
            lastName: request.LastName ?? user.LastName,
            email: nextEmail,
            role: request.Role ?? user.Role,
            department: request.Department ?? user.Department,
            isActive: request.IsActive ?? user.IsActive);

        await db.SaveChangesAsync(ct);
        return user.ToDto();
    }

    public async Task<UserDto> SetActiveStateAsync(int id, bool active, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new NotFoundException($"User {id} was not found.");

        if (active) user.Activate();
        else user.Deactivate();

        await db.SaveChangesAsync(ct);
        return user.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
            ?? throw new NotFoundException($"User {id} was not found.");

        db.Users.Remove(user);
        await db.SaveChangesAsync(ct);
    }
}
