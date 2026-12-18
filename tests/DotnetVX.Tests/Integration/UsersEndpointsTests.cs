using System.Net;
using System.Net.Http.Json;
using DotnetVX.Api.Core.Common;
using DotnetVX.Api.Features.Users;
using Microsoft.AspNetCore.Mvc;

namespace DotnetVX.Tests.Integration;

public sealed class UsersEndpointsTests(CustomWebApplicationFactory factory)
    : IClassFixture<CustomWebApplicationFactory>
{
    [Fact]
    public async Task List_And_Summary_Return_Seeded_Users()
    {
        using var client = await factory.CreateAuthenticatedClientAsync("viewer@dotnetvx.dev");

        var list = await client.GetFromJsonAsync<PagedResult<UserDto>>("/api/users?page=1&pageSize=3");
        var summary = await client.GetFromJsonAsync<UserSummaryDto>("/api/users/summary");

        Assert.NotNull(list);
        Assert.Equal(3, list.Items.Count);
        Assert.True(list.Total >= 6);

        Assert.NotNull(summary);
        Assert.True(summary.TotalUsers >= 6);
        Assert.True(summary.AdminUsers >= 2);
    }

    [Fact]
    public async Task Viewer_Cannot_Create_Or_Delete_Users_Returns_403()
    {
        using var viewerClient = await factory.CreateAuthenticatedClientAsync("viewer@dotnetvx.dev");

        var createResponse = await viewerClient.PostAsJsonAsync("/api/users", new
        {
            firstName = "Test",
            lastName = "User",
            email = "forbidden@dotnetvx.dev",
            role = "viewer",
            department = "QA",
        });

        var deleteResponse = await viewerClient.DeleteAsync(new Uri("/api/users/1", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Forbidden, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Admin_Can_Create_Toggle_State_And_Delete_User()
    {
        using var adminClient = await factory.CreateAuthenticatedClientAsync("admin@dotnetvx.dev");

        // Create
        var createResponse = await adminClient.PostAsJsonAsync("/api/users", new
        {
            firstName = "Priya",
            lastName = "Nair",
            email = "priya.nair@dotnetvx.dev",
            role = "editor",
            department = "Platform",
            isActive = true,
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(created);
        Assert.True(created.IsActive);

        // Duplicate email returns 409 Conflict ProblemDetails
        var conflictResponse = await adminClient.PostAsJsonAsync("/api/users", new
        {
            firstName = "Priya",
            lastName = "Duplicate",
            email = "priya.nair@dotnetvx.dev",
            role = "viewer",
            department = "Platform",
        });
        Assert.Equal(HttpStatusCode.Conflict, conflictResponse.StatusCode);
        var conflictProblem = await conflictResponse.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(409, conflictProblem?.Status);

        // Deactivate workflow endpoint
        var deactivateResponse = await adminClient.PostAsync(
            new Uri($"/api/users/{created.Id}/deactivate", UriKind.Relative),
            content: null);
        deactivateResponse.EnsureSuccessStatusCode();
        var deactivated = await deactivateResponse.Content.ReadFromJsonAsync<UserDto>();
        Assert.NotNull(deactivated);
        Assert.False(deactivated.IsActive);

        // Delete & verify 404
        var deleteResponse = await adminClient.DeleteAsync(new Uri($"/api/users/{created.Id}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var missingResponse = await adminClient.GetAsync(new Uri($"/api/users/{created.Id}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }
}
