using DotnetVX.Api.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using NetArchTest.Rules;

namespace DotnetVX.Tests.Architecture;

public sealed class ArchitectureTests
{
    private static readonly System.Reflection.Assembly ApiAssembly = typeof(Program).Assembly;

    [Fact]
    public void Core_Should_Not_Depend_On_Infrastructure_Or_Features()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("DotnetVX.Api.Core")
            .ShouldNot()
            .HaveDependencyOnAny(
                "DotnetVX.Api.Infrastructure",
                "DotnetVX.Api.Features",
                "Microsoft.EntityFrameworkCore",
                "Microsoft.AspNetCore")
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Infrastructure_Should_Not_Depend_On_Features()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("DotnetVX.Api.Infrastructure")
            .ShouldNot()
            .HaveDependencyOn("DotnetVX.Api.Features")
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }

    [Fact]
    public void Feature_Slices_Should_Not_Cross_Depend()
    {
        var authToUsers = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("DotnetVX.Api.Features.Auth")
            .ShouldNot()
            .HaveDependencyOn("DotnetVX.Api.Features.Users")
            .GetResult();

        var usersToAuth = Types.InAssembly(ApiAssembly)
            .That()
            .ResideInNamespace("DotnetVX.Api.Features.Users")
            .ShouldNot()
            .HaveDependencyOn("DotnetVX.Api.Features.Auth")
            .GetResult();

        Assert.True(authToUsers.IsSuccessful, string.Join(", ", authToUsers.FailingTypeNames ?? []));
        Assert.True(usersToAuth.IsSuccessful, string.Join(", ", usersToAuth.FailingTypeNames ?? []));
    }

    [Fact]
    public void Controllers_Should_Not_Depend_On_AppDbContext_Directly()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That()
            .Inherit(typeof(ControllerBase))
            .ShouldNot()
            .HaveDependencyOn(typeof(AppDbContext).FullName!)
            .GetResult();

        Assert.True(result.IsSuccessful, string.Join(", ", result.FailingTypeNames ?? []));
    }
}
