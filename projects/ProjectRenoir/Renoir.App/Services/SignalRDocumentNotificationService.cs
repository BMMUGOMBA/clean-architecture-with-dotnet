using Microsoft.AspNetCore.SignalR;
using Renoir.App.Hubs;
using Renoir.Application.Interfaces;

namespace Renoir.App.Services;

public sealed class SignalRDocumentNotificationService
    : IDocumentNotificationService
{
    private readonly IHubContext<DocumentNotificationHub>
        _hubContext;

    public SignalRDocumentNotificationService(
        IHubContext<DocumentNotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyDocumentsChangedAsync(
        CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients.All.SendAsync(
            "DemoNotification",
            "Document catalogue refresh requested.",
            cancellationToken
        );
    }
}