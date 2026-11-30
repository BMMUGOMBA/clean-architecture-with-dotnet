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
 [Fact]
 public void CreateRelease_WithMultipleValidInputs_StoresAllReleases()
    {
        //Arrange 
        InMemoryReleaseStorage storage = new();
        ReleaseService service = new(storage);

        // Act
    service.CreateRelease(
        "Project Renoir",
        "1.0.0",
        "Initial release"
    );

    service.CreateRelease(
        "Project Renoir",
        "2.0.0",
        "Second release"
    );

    service.CreateRelease(
        "Project Renoir",
        "3.0.0",
        "Third release"
    );

    // Assert
    Assert.Equal(3, storage.GetAll().Count);
    }

    [Fact]
    public void CreateRelease_WithMultipleValidInputs_PreserveOrder()
    {
        // 
        InMemoryReleaseStorage storage = new();
        ReleaseService service = new(storage);

        //Act
        service.CreateRelease(
        "Project Renoir",
        "1.0.0",
        "Initial release"
    );

    service.CreateRelease(
        "Project Renoir",
        "2.0.0",
        "Second release"
    );

    //Assert
    Assert.Collection(
        storage.GetAll(),

        release =>
        {
            Assert.Equal("1.0.0", release.Version);
            Assert.Equal("Initial release", release.Description);
        },

        release =>
        {
            Assert.Equal("2.0.0", release.Version);
            Assert.Equal("Second release", release.Description);
        }
    );
    }


[Fact]
public void CreateRelease_WithInvalidInput_PreservesExistingReleases()
{
    // Arrange
    InMemoryReleaseStorage storage = new();

    ReleaseService service = new(storage);

    service.CreateRelease(
        "Project Renoir",
        "1.0.0",
        "Initial release"
    );

    // Act
    bool result = service.CreateRelease(
        "",
        "2.0.0",
        "Invalid release"
    );

    // Assert
    Assert.False(result);

    Release release = Assert.Single(
        storage.GetAll()
    );

    Assert.Equal("Project Renoir", release.ProductName);
    Assert.Equal("1.0.0", release.Version);
    Assert.Equal("Initial release", release.Description);
}

}