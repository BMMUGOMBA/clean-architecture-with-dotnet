using Xunit;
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
            "1.0.0",
            "Initial release"
        );

        //Assert
        Assert.True(result);
        
    }
}