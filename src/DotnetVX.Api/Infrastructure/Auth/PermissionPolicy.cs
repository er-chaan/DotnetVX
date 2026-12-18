using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace DotnetVX.Api.Infrastructure.Auth;

public static class RolePermissionCatalog
{
    public const string PermissionClaimType = "permission";

    private static readonly Dictionary<string, string[]> RolePermissions =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = ["users:read", "users:write", "users:delete"],
            ["editor"] = ["users:read", "users:write"],
            ["viewer"] = ["users:read"],
        };

    public static IReadOnlyList<string> GetPermissionsForRole(string role)
    {
        return RolePermissions.TryGetValue(role, out var permissions) ? permissions : [];
    }
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public sealed class RequirePermissionAttribute(string permission)
    : AuthorizeAttribute(policy: $"{PolicyPrefix}{permission}")
{
    public const string PolicyPrefix = "Permission:";
}

public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;

public sealed class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        if (context.User.HasClaim(RolePermissionCatalog.PermissionClaimType, requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public sealed class PermissionAuthorizationPolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override async Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (policyName.StartsWith(RequirePermissionAttribute.PolicyPrefix, StringComparison.Ordinal))
        {
            var permission = policyName[RequirePermissionAttribute.PolicyPrefix.Length..];
            return new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .AddRequirements(new PermissionRequirement(permission))
                .Build();
        }

        return await base.GetPolicyAsync(policyName);
    }
}
