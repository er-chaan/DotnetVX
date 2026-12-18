using System.ComponentModel.DataAnnotations;

namespace DotnetVX.Api.Features.Users;

public sealed record UserDto(
    int Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string Role,
    string Department,
    bool IsActive,
    DateTimeOffset CreatedAt);

public sealed record UserSummaryDto(
    int TotalUsers,
    int ActiveUsers,
    int InactiveUsers,
    int AdminUsers);

public sealed record CreateUserRequest(
    [param: Required, MinLength(2), MaxLength(100)] string FirstName,
    [param: Required, MinLength(2), MaxLength(100)] string LastName,
    [param: Required, EmailAddress, MaxLength(200)] string Email,
    [param: Required, RegularExpression("^(admin|editor|viewer)$", ErrorMessage = "Role must be admin, editor, or viewer.")] string Role,
    [param: Required, MinLength(2), MaxLength(100)] string Department,
    bool IsActive = true);

public sealed record UpdateUserRequest(
    [param: MinLength(2), MaxLength(100)] string? FirstName,
    [param: MinLength(2), MaxLength(100)] string? LastName,
    [param: EmailAddress, MaxLength(200)] string? Email,
    [param: RegularExpression("^(admin|editor|viewer)$", ErrorMessage = "Role must be admin, editor, or viewer.")] string? Role,
    [param: MinLength(2), MaxLength(100)] string? Department,
    bool? IsActive);
