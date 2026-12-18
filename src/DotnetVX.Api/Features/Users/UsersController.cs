using DotnetVX.Api.Core.Common;
using DotnetVX.Api.Infrastructure.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DotnetVX.Api.Features.Users;

[ApiController]
[Route("api/users")]
[Tags("Users")]
[Authorize]
public sealed class UsersController(UserService userService) : ControllerBase
{
    [HttpGet]
    [RequirePermission("users:read")]
    [EndpointSummary("List users (paginated & searchable)")]
    [ProducesResponseType<PagedResult<UserDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<UserDto>>> List(
        [FromQuery] PageQuery query,
        CancellationToken ct)
    {
        return Ok(await userService.ListAsync(query, ct));
    }

    [HttpGet("summary")]
    [RequirePermission("users:read")]
    [EndpointSummary("Get directory summary counts (raw SQL query)")]
    [ProducesResponseType<UserSummaryDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<UserSummaryDto>> Summary(CancellationToken ct)
    {
        return Ok(await userService.GetSummaryAsync(ct));
    }

    [HttpGet("{id:int}")]
    [RequirePermission("users:read")]
    [EndpointSummary("Get a single user by ID")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(int id, CancellationToken ct)
    {
        return Ok(await userService.GetByIdAsync(id, ct));
    }

    [HttpPost]
    [RequirePermission("users:write")]
    [EndpointSummary("Create a new user")]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<HttpValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken ct)
    {
        var created = await userService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}")]
    [RequirePermission("users:write")]
    [EndpointSummary("Partially update an existing user")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserDto>> Update(
        int id,
        [FromBody] UpdateUserRequest request,
        CancellationToken ct)
    {
        return Ok(await userService.UpdateAsync(id, request, ct));
    }

    [HttpPost("{id:int}/activate")]
    [RequirePermission("users:write")]
    [EndpointSummary("Activate a user account")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> Activate(int id, CancellationToken ct)
    {
        return Ok(await userService.SetActiveStateAsync(id, active: true, ct));
    }

    [HttpPost("{id:int}/deactivate")]
    [RequirePermission("users:write")]
    [EndpointSummary("Deactivate a user account")]
    [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> Deactivate(int id, CancellationToken ct)
    {
        return Ok(await userService.SetActiveStateAsync(id, active: false, ct));
    }

    [HttpDelete("{id:int}")]
    [RequirePermission("users:delete")]
    [EndpointSummary("Delete a user")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await userService.DeleteAsync(id, ct);
        return NoContent();
    }
}
