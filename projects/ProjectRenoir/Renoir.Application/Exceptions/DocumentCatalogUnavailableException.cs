namespace Renoir.Application.Exceptions;

public sealed class DocumentCatalogUnavailableException
    : Exception
{
    public DocumentCatalogUnavailableException(
        string message,
        Exception? innerException = null)
        : base(message, innerException)
    {
    }
}