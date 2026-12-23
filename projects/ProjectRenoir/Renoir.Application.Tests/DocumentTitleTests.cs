using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public class DocumentTitleTests
{
    [Fact]
    public void Constructor_ValidTitle_CreatesValueObject()
    {
        var title = new DocumentTitle("Merchant Portal");

        Assert.Equal("Merchant Portal", title.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyTitle_ThrowsException(
        string value)
    {
        Assert.Throws<ArgumentException>(
            () => new DocumentTitle(value)
        );
    }

    [Fact]
    public void Constructor_ContainsWhitespace_TrimsValue()
    {
        var title = new DocumentTitle("  Merchant Portal  ");

        Assert.Equal("Merchant Portal", title.Value);
    }

    [Fact]
    public void EqualValues_ReturnsTrue()
    {
        var first = new DocumentTitle("Merchant Portal");

        var second = new DocumentTitle("Merchant Portal");

        Assert.Equal(first, second);
    }
}