using Renoir.Application.Services;
using Renoir.Domain.AccessControl;
using Renoir.Domain.Services;
using Xunit;

namespace Renoir.Application.Tests;

public class PermissionEvaluationServiceTests
{
    [Fact]
    public void HasPermission_MissingMembership_ReturnsFalse()
    {
        // Arrange
        var service = new PermissionEvaluationService();

        // Act
        bool result = service.HasPermission(
            "USER-001",
            1,
            null,
            ProductPermission.Read
        );

        // Assert
        Assert.False(result);
    }

    [Fact]
public void HasPermission_InjectedPolicy_EvaluatesMembership()
{
    // Arrange
    var policy = new ProductPermissionPolicy();

    var service = new PermissionEvaluationService(policy);

    // Act
    bool result = service.HasPermission(
        "USER-001",
        1,
        null,
        ProductPermission.Read
    );

    // Assert
    Assert.False(result);
}

[Fact]
public void Constructor_NullPolicy_ThrowsException()
{
    Assert.Throws<ArgumentNullException>(
        () => new PermissionEvaluationService(null!)
    );
}
}