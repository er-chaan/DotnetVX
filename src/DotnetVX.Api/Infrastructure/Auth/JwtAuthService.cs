using System.Globalization;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DotnetVX.Api.Core.Auth;
using DotnetVX.Api.Core.Common;
using DotnetVX.Api.Core.Config;
using DotnetVX.Api.Core.Entities;
using DotnetVX.Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace DotnetVX.Api.Infrastructure.Auth;

public sealed class JwtAuthService(
    AppDbContext db,
    IOptions<JwtOptions> jwtOptions,
    TimeProvider timeProvider) : IAuthService
{
    private readonly JwtOptions _jwt = jwtOptions.Value;
    private readonly JsonWebTokenHandler _tokenHandler = new();

    public async Task<AuthSessionResult> LoginAsync(LoginCredentials credentials, CancellationToken ct = default)
    {
        var normalizedEmail = credentials.Email.Trim().ToLowerInvariant();
        var account = await db.AuthAccounts
            .FirstOrDefaultAsync(a => a.Email == normalizedEmail && a.IsActive, ct);

        if (account is null || !PasswordHasher.Verify(credentials.Password, account.PasswordHash))
        {
            throw new UnauthorizedException("Invalid email or password.");
        }

        return await IssueSessionAsync(account, ct);
    }

    public async Task<AuthSessionResult> RefreshAsync(string refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new UnauthorizedException("Refresh token is required.");
        }

        var stored = await db.RefreshTokens
            .Include(t => t.AuthAccount)
            .FirstOrDefaultAsync(t => t.Token == refreshToken, ct);

        var now = timeProvider.GetUtcNow();
        if (stored is null || stored.AuthAccount is null || !stored.AuthAccount.IsActive || !stored.IsUsable(now))
        {
            throw new UnauthorizedException("Refresh token is invalid or expired.");
        }

        stored.Revoke();
        return await IssueSessionAsync(stored.AuthAccount, ct);
    }

    public async Task LogoutAsync(string? refreshToken, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return;
        }

        var stored = await db.RefreshTokens.FirstOrDefaultAsync(t => t.Token == refreshToken, ct);
        if (stored is not null && !stored.IsRevoked)
        {
            stored.Revoke();
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<AuthUser?> GetCurrentUserAsync(int userId, CancellationToken ct = default)
    {
        var account = await db.AuthAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == userId && a.IsActive, ct);

        return account is null ? null : MapAuthUser(account);
    }

    private async Task<AuthSessionResult> IssueSessionAsync(AuthAccount account, CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow();
        var accessExpires = now.AddMinutes(_jwt.AccessTokenMinutes);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, account.Id.ToString(CultureInfo.InvariantCulture)),
            new(JwtRegisteredClaimNames.Email, account.Email),
            new(JwtRegisteredClaimNames.Name, account.Name),
            new(ClaimTypes.Role, account.Role),
        };

        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = _jwt.Issuer,
            Audience = _jwt.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = now.UtcDateTime,
            Expires = accessExpires.UtcDateTime,
            SigningCredentials = credentials,
        };

        var accessToken = _tokenHandler.CreateToken(descriptor);
        var refreshTokenValue = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

        db.RefreshTokens.Add(new RefreshToken
        {
            Token = refreshTokenValue,
            AuthAccountId = account.Id,
            CreatedAt = now,
            ExpiresAt = now.AddDays(_jwt.RefreshTokenDays),
            IsRevoked = false,
        });

        await db.SaveChangesAsync(ct);

        return new AuthSessionResult(
            AccessToken: accessToken,
            RefreshToken: refreshTokenValue,
            ExpiresIn: _jwt.AccessTokenMinutes * 60,
            User: MapAuthUser(account));
    }

    private static AuthUser MapAuthUser(AuthAccount account)
    {
        return new AuthUser(
            Id: account.Id,
            Email: account.Email,
            Name: account.Name,
            Roles: [account.Role],
            Permissions: RolePermissionCatalog.GetPermissionsForRole(account.Role));
    }
}
