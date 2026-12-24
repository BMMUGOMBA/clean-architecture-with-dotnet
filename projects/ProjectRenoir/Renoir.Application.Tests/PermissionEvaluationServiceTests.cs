using Renoir.Application.Services;
using Renoir.Domain.AccessControl;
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
}