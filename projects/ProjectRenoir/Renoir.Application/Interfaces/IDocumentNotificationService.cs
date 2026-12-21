namespace Renoir.Application.Interfaces;

public interface IDocumentNotificationService
{
    Task NotifyDocumentsChangedAsync(
        CancellationToken cancellationToken = default
    );
}