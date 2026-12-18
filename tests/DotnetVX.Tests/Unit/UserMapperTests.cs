using DotnetVX.Api.Core.Entities;
using DotnetVX.Api.Features.Users;

namespace DotnetVX.Tests.Unit;

public sealed class UserMapperTests
{
    [Fact]
    public void ToDto_Maps_Entity_Fields_Cleanly()
    {
        var created = new DateTimeOffset(2026, 12, 1, 10, 0, 0, TimeSpan.Zero);
        var user = new User
        {
            Id = 42,
            FirstName = "Ava",
            LastName = "Sharma",
            Email = "ava@dotnetvx.dev",
            Role = "admin",
            Department = "Architecture",
            IsActive = true,
            CreatedAt = created,
        };

        var dto = user.ToDto();

        Assert.Equal(42, dto.Id);
        Assert.Equal("Ava Sharma", dto.FullName);
        Assert.Equal("admin", dto.Role);
        Assert.True(dto.IsActive);
        Assert.Equal(created, dto.CreatedAt);
    }

    [Fact]
    public void Activate_And_Deactivate_Toggle_IsActive_State()
    {
        var user = new User { IsActive = true };

        user.Deactivate();
        Assert.False(user.IsActive);

        user.Activate();
        Assert.True(user.IsActive);
    }
}
