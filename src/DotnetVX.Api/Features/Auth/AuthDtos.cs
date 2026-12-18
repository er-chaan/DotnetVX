using System.ComponentModel.DataAnnotations;

namespace DotnetVX.Api.Features.Auth;

public sealed record LoginRequest(
    [param: Required, EmailAddress] string Email,
    [param: Required] string Password);

public sealed record RefreshRequest(
    [param: Required] string RefreshToken);

public sealed record LogoutRequest(string? RefreshToken);
