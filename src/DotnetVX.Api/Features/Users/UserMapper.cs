using DotnetVX.Api.Core.Entities;

namespace DotnetVX.Api.Features.Users;

/// <summary>
/// Pure static Anti-Corruption mapper isolating persistence entities from API DTOs.
/// </summary>
public static class UserMapper
{
    public static UserDto ToDto(this User user)
    {
        return new UserDto(
            Id: user.Id,
            FirstName: user.FirstName,
            LastName: user.LastName,
            FullName: $"{user.FirstName} {user.LastName}".Trim(),
            Email: user.Email,
            Role: user.Role,
            Department: user.Department,
            IsActive: user.IsActive,
            CreatedAt: user.CreatedAt);
    }
}
