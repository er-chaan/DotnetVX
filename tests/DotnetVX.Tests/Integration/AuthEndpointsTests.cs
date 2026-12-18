using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DotnetVX.Api.Core.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DotnetVX.Tests.Integration;

public sealed class AuthEndpointsTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task Health_Endpoints_Return_Ok()
    {
        using var client = factory.CreateClient();

        var live = await client.GetAsync(new Uri("/health/live", UriKind.Relative));
        var ready = await client.GetAsync(new Uri("/health/ready", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ready.StatusCode);
    }

    [Fact]
    public async Task Login_With_Invalid_Credentials_Returns_ProblemDetails_401()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@dotnetvx.dev",
            password = "WrongPassword!",
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(401, problem.Status);
        Assert.True(response.Headers.Contains("X-Correlation-Id"));
    }

    [Fact]
    public async Task Refresh_Rotates_Token_And_Invalidates_Previous_Token()
    {
        using var client = factory.CreateClient();

        var loginResponse = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "admin@dotnetvx.dev",
            password = "Password123!",
        });
        loginResponse.EnsureSuccessStatusCode();
        var initialSession = await loginResponse.Content.ReadFromJsonAsync<AuthSessionResult>();
        Assert.NotNull(initialSession);

        var refreshResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = initialSession.RefreshToken,
        });
        refreshResponse.EnsureSuccessStatusCode();
        var rotated = await refreshResponse.Content.ReadFromJsonAsync<AuthSessionResult>();
        Assert.NotNull(rotated);
        Assert.NotEqual(initialSession.RefreshToken, rotated.RefreshToken);

        // Reusing revoked refresh token must fail with 401
        var replayResponse = await client.PostAsJsonAsync("/api/auth/refresh", new
        {
            refreshToken = initialSession.RefreshToken,
        });
        Assert.Equal(HttpStatusCode.Unauthorized, replayResponse.StatusCode);

        // /me works with new access token
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", rotated.AccessToken);
        var meResponse = await client.GetAsync(new Uri("/api/auth/me", UriKind.Relative));
        meResponse.EnsureSuccessStatusCode();
        var me = await meResponse.Content.ReadFromJsonAsync<AuthUser>();
        Assert.NotNull(me);
        Assert.Equal("admin@dotnetvx.dev", me.Email);
        Assert.Contains("users:delete", me.Permissions);
    }
}
