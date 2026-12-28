using Renoir.Notifications.Api.Contracts;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Service = "Renoir.Notifications.Api",
        Status = "Healthy"
    });
});

app.MapPost(
    "/api/notifications/document-renamed",
    (DocumentRenamedRequest request,
     ILogger<Program> logger) =>
{
    if (request.EventId == Guid.Empty ||
        request.ProductId <= 0 ||
        request.DocumentId <= 0)
    {
        return Results.BadRequest(new
        {
            Message = "Invalid notification request."
        });
    }

    logger.LogInformation(
        "Document {DocumentId} in product {ProductId} " +
        "was renamed. Event ID: {EventId}",
        request.DocumentId,
        request.ProductId,
        request.EventId
    );

    return Results.Ok(new
    {
        request.EventId,
        Message = "Notification logged."
    });
});

app.Run();