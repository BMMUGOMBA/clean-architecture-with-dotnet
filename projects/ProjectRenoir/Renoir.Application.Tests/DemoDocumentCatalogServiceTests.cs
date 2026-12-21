using Renoir.Application.Services;
using Renoir.Domain.Documents;
using Xunit;

namespace Renoir.Application.Tests;

public class DemoDocumentCatalogServiceTests
{
    private readonly DemoDocumentCatalogService _service =
        new();

    [Theory]
    [InlineData(1, 2)]
    [InlineData(2, 1)]
    [InlineData(3, 0)]
    [InlineData(99, 0)]
    public void GetDocumentsByProductId_ReturnsExpectedCount(
        int productId,
        int expectedCount)
    {
        // Act
        var documents =
            _service.GetDocumentsByProductId(productId);

        // Assert
        Assert.Equal(expectedCount, documents.Count);

        Assert.All(documents, document =>
            Assert.Equal(productId, document.ProductId));
    }

    //Test a succesful document retrival
    [Fact]
public void GetDocumentById_ExistingDocument_ReturnsDocument()
{
    // Act
    var document = _service.GetDocumentById(1, 1);

    // Assert
    Assert.NotNull(document);

    Assert.Equal(1, document.Id);
    Assert.Equal(1, document.ProductId);
    Assert.Equal("Merchant Portal v1.2.0", document.Title);
}

//Test a non existent document
[Fact]
public void GetDocumentById_UnknownDocument_ReturnsNull()
{
    // Act
    var document = _service.GetDocumentById(1, 99);

    // Assert
    Assert.Null(document);
}

//test product specific retrival
[Fact]
public void GetDocumentById_DifferentProduct_ReturnsNull()
{
    // Act
    var document = _service.GetDocumentById(1, 3);

    // Assert
    Assert.Null(document);
}

//test document items
[Fact]
public void GetDocumentById_ReturnsAssociatedItems()
{
    // Act
    var document = _service.GetDocumentById(1, 1);

    // Assert
    Assert.NotNull(document);

    Assert.Equal(2, document.Items.Count);

    Assert.Contains(
        document.Items,
        item => item.Type == DocumentItemType.BugFix
    );

    Assert.Contains(
        document.Items,
        item => item.Type == DocumentItemType.NewFeature
    );
}

//Test document type and status
[Fact]
public void GetDocumentById_ReturnsCorrectTypeAndStatus()
{
    // Act
    var document = _service.GetDocumentById(1, 2);

    // Assert
    Assert.NotNull(document);

    Assert.Equal(DocumentType.Roadmap, document.Type);

    Assert.Equal(DocumentStatus.Draft, document.Status);
}

}