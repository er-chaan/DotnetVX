using System.Security.Claims;
using DotnetVX.Api.Core.Auth;
using DotnetVX.Api.Core.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetVX.Api.Features.Auth;

[ApiController]
[Route("api/auth")]
[Tags("Auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EndpointSummary("Sign in and issue JWT access + refresh tokens")]
    [ProducesResponseType<AuthSessionResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthSessionResult>> Login(
        [FromBody] LoginRequest request,
        CancellationToken ct)
    {
        var session = await authService.LoginAsync(
            new LoginCredentials(request.Email, request.Password),
            ct);
        return Ok(session);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [EndpointSummary("Rotate refresh token and issue a new token pair")]
    [ProducesResponseType<AuthSessionResult>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthSessionResult>> Refresh(
        [FromBody] RefreshRequest request,
        CancellationToken ct)
    {
        var session = await authService.RefreshAsync(request.RefreshToken, ct);
        return Ok(session);
    }

    [HttpPost("logout")]
    [Authorize]
    [EndpointSummary("Revoke the active refresh token")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest? request,
        CancellationToken ct)
    {
        await authService.LogoutAsync(request?.RefreshToken, ct);
        return NoContent();
    }

    [HttpGet("me")]
    [Authorize]
    [EndpointSummary("Get current authenticated user profile")]
    [ProducesResponseType<AuthUser>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthUser>> Me(CancellationToken ct)
    {
        var sub = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(sub, out var userId))
        {
            throw new UnauthorizedException("Invalid subject claim.");
        }

        var current = await authService.GetCurrentUserAsync(userId, ct)
            ?? throw new UnauthorizedException("Authenticated account no longer exists.");

        return Ok(current);
    }
}
