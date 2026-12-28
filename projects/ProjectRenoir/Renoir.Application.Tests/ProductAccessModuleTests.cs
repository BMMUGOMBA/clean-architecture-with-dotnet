using Renoir.Application.Modules.AccessControl;
using Renoir.Application.Tests.TestDoubles;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Services;
using Xunit;

namespace Renoir.Application.Tests;

public class ProductAccessModuleTests
{
    [Fact]
    public void HasPermission_OwnerCanWrite()
    {
        var membership = new ProductMembership(
            "USER-001",
            1,
            ProductRole.Owner
        );

        var module = new ProductAccessModule(
            new StubProductMembershipStore(membership),
            new ProductPermissionPolicy()
        );

        bool result = module.HasPermission(
            "USER-001",
            1,
            ProductPermission.Write
        );

        Assert.True(result);
    }

    [Fact]
    public void HasPermission_ViewerCannotWrite()
    {
        var membership = new ProductMembership(
            "USER-001",
            1,
            ProductRole.Viewer
        );

        var module = new ProductAccessModule(
            new StubProductMembershipStore(membership),
            new ProductPermissionPolicy()
        );

        bool result = module.HasPermission(
            "USER-001",
            1,
            ProductPermission.Write
        );

        Assert.False(result);
    }

    [Fact]
    public void HasPermission_MissingMembership_ReturnsFalse()
    {
        var module = new ProductAccessModule(
            new StubProductMembershipStore(null),
            new ProductPermissionPolicy()
        );

        bool result = module.HasPermission(
            "USER-999",
            1,
            ProductPermission.Write
        );

        Assert.False(result);
    }
}