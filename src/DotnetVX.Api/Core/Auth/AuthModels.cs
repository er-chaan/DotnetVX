namespace DotnetVX.Api.Core.Auth;

public sealed record AuthUser(
    int Id,
    string Email,
    string Name,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

public sealed record AuthSessionResult(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    AuthUser User);

public sealed record LoginCredentials(string Email, string Password);
