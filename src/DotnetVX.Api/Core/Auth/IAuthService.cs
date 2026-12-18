namespace DotnetVX.Api.Core.Auth;

/// <summary>
/// Universal authentication port.
/// Swap the default JWT adapter for Entra ID, Keycloak/OIDC, or Auth0 without changing controllers.
/// </summary>
public interface IAuthService
{
    Task<AuthSessionResult> LoginAsync(LoginCredentials credentials, CancellationToken ct = default);
    Task<AuthSessionResult> RefreshAsync(string refreshToken, CancellationToken ct = default);
    Task LogoutAsync(string? refreshToken, CancellationToken ct = default);
    Task<AuthUser?> GetCurrentUserAsync(int userId, CancellationToken ct = default);
}
