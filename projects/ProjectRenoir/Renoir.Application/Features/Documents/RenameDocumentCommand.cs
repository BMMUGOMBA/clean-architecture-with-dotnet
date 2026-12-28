namespace Renoir.Application.Commands;

public sealed record RenameDocumentCommand(
    string UserId,
    int ProductId,
    int DocumentId,
    string NewTitle
);