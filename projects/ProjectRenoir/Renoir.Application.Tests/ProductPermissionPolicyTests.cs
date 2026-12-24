using Renoir.Application.Services;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Services;
using Xunit;

namespace Renoir.Application.Tests;

public class ProductPermissionPolicyTests
{
    private readonly PermissionEvaluationService _service =
        new();

    [Theory]
    [InlineData(ProductRole.Viewer, ProductPermission.Read, true)]
    [InlineData(ProductRole.Viewer, ProductPermission.Write, false)]
    [InlineData(ProductRole.Contributor, ProductPermission.Write, true)]
    [InlineData(ProductRole.Contributor, ProductPermission.ManageMembers, false)]
    [InlineData(ProductRole.Owner, ProductPermission.ManageMembers, true)]
    [InlineData(ProductRole.Guest, ProductPermission.Read, false)]
    public void HasPermission_ReturnsExpectedRolePermission(
        ProductRole role,
        ProductPermission permission,
        bool expected)
    {
        // Arrange
        var membership = new ProductMembership(
            "USER-001",
            1,
            role
        );

        // Act
        bool result = _service.HasPermission(
            "USER-001",
            1,
            membership,
            permission
        );

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
public void HasPermission_ExplicitGrant_ReturnsTrue()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Viewer,
        GrantedPermissions: ProductPermission.Write
    );

    // Act
    bool result = _service.HasPermission(
        "USER-001",
        1,
        membership,
        ProductPermission.Write
    );

    // Assert
    Assert.True(result);
}

[Fact]
public void HasPermission_ExplicitDenial_ReturnsFalse()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Owner,
        DeniedPermissions: ProductPermission.Download
    );

    // Act
    bool result = _service.HasPermission(
        "USER-001",
        1,
        membership,
        ProductPermission.Download
    );

    // Assert
    Assert.False(result);
}

[Fact]
public void HasPermission_GrantAndDenial_DenialWins()
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Viewer,
        GrantedPermissions: ProductPermission.Write,
        DeniedPermissions: ProductPermission.Write
    );

    // Act
    bool result = _service.HasPermission(
        "USER-001",
        1,
        membership,
        ProductPermission.Write
    );

    // Assert
    Assert.False(result);
}

[Fact]
public void HasPermission_NullMembership_ReturnsFalse()
{
    bool result = _service.HasPermission(
        "USER-001",
        1,
        null,
        ProductPermission.Read
    );

    Assert.False(result);
}

[Theory]
[InlineData("USER-002", 1)]
[InlineData("USER-001", 2)]
[InlineData("", 1)]
[InlineData("USER-001", 0)]
public void HasPermission_InvalidMembership_ReturnsFalse(
    string userId,
    int productId)
{
    // Arrange
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Owner
    );

    // Act
    bool result = _service.HasPermission(
        userId,
        productId,
        membership,
        ProductPermission.Read
    );

    // Assert
    Assert.False(result);
}

[Theory]
[InlineData(ProductPermission.None)]
[InlineData((ProductPermission)16)]
public void HasPermission_InvalidPermission_ReturnsFalse(
    ProductPermission permission)
{
    var membership = new ProductMembership(
        "USER-001",
        1,
        ProductRole.Owner
    );

    bool result = _service.HasPermission(
        "USER-001",
        1,
        membership,
        permission
    );

    Assert.False(result);
}

[Theory]
[InlineData(ProductRole.Viewer, false)]
[InlineData(ProductRole.Contributor, true)]
public void HasPermission_MultiplePermissions_ChecksAll(
    ProductRole role,
    bool expected)
{
    var membership = new ProductMembership(
        "USER-001",
        1,
        role
    );

    bool result = _service.HasPermission(
        "USER-001",
        1,
        membership,
        ProductPermission.Read |
        ProductPermission.Write
    );

    Assert.Equal(expected, result);
}
}