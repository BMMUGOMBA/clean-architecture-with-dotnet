using Xunit;
using ReleaseManager.Domain;
using ReleaseManager.Business;
using ReleaseManager.Persistence;
using System.Reflection;

namespace ReleaseManager.Business.Tests;

public class ReleaseServiceTests
{
    [Fact]
    public void CreateRelease_WithValidInput_ReturnsTrue()
    {
        //Arrange
        InMemoryReleaseStorage storage = new InMemoryReleaseStorage();

        ReleaseService service = new ReleaseService(storage);

        //Act
        bool result = service.CreateRelease(
            "Project Renoir",
            "2.0.0",
            "Second release"
        );

        //Assert
        Assert.True(result);
        
    }


[Fact]
public void CreateRelease_WithValidInput_StoresRelease()
{
    // Arrange
    InMemoryReleaseStorage storage =
        new InMemoryReleaseStorage();

    ReleaseService service =
        new ReleaseService(storage);

    // Act
    service.CreateRelease(
        "Project Renoir",
        "2.0.0",
        "Second release"
    );

    // Assert
    Release release = Assert.Single(storage.GetAll());

    Assert.Equal("Project Renoir", release.ProductName);
    Assert.Equal("2.0.0", release.Version);
    Assert.Equal("Second release", release.Description);
}

[Theory]
[InlineData("", "1.0.0", "Initial release")]
[InlineData("Project Renoir", "", "Initial release")]
[InlineData("Project Renoir", "1.0.0", "")]

[InlineData(null, "1.0.0", "Initial release")]
[InlineData("Project Renoir", null, "Initial release")]
[InlineData("Project Renoir", "1.0.0", null)]

[InlineData("   ", "1.0.0", "Initial release")]
[InlineData("Project Renoir", "   ", "Initial release")]
[InlineData("Project Renoir", "1.0.0", "   ")]
public void CreateRelease_WithInvalidInput_ReturnsFalse(
    string? productName,
    string? version,
    string? description)
{
    // Arrange
    InMemoryReleaseStorage storage =
        new InMemoryReleaseStorage();

    ReleaseService service =
        new ReleaseService(storage);

    // Act
    bool result = service.CreateRelease(
        productName,
        version,
        description
    );

    // Assert
    Assert.False(result);

    Assert.Empty(storage.GetAll());
}

}