using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace DotnetVX.Api.Infrastructure.Auth;

/// <summary>
/// Maps coarse role claims (e.g. from local JWT, Microsoft Entra ID, or OIDC)
/// into fine-grained application permission claims on each authenticated request.
/// </summary>
public sealed class AppClaimsTransformation : IClaimsTransformation
{
    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity is not ClaimsIdentity identity || !identity.IsAuthenticated)
        {
            return Task.FromResult(principal);
        }

        var existingPermissions = principal
            .FindAll(RolePermissionCatalog.PermissionClaimType)
            .Select(c => c.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var roles = principal
            .FindAll(ClaimTypes.Role)
            .Concat(principal.FindAll("role"))
            .Concat(principal.FindAll("roles"))
            .Select(c => c.Value)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        foreach (var role in roles)
        {
            foreach (var permission in RolePermissionCatalog.GetPermissionsForRole(role))
            {
                if (existingPermissions.Add(permission))
                {
                    identity.AddClaim(new Claim(RolePermissionCatalog.PermissionClaimType, permission));
                }
            }
        }

        return Task.FromResult(principal);
    }
}
