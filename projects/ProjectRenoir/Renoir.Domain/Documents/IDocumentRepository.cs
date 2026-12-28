namespace Renoir.Domain.Documents;

public interface IDocumentRepository
{
    Document? FindById(
        int productId,
        int documentId
    );

    void Save(Document document);
}