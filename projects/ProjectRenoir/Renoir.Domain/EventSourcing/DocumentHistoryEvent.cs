using Renoir.Domain.Documents;

namespace Renoir.Domain.EventSourcing;

public abstract record DocumentHistoryEvent;

public sealed record DocumentDraftRecorded(
    int DocumentId,
    int ProductId,
    string Title,
    DocumentType Type,
    DateOnly ReleaseDate
) : DocumentHistoryEvent;

public sealed record DocumentTitleChanged(
    string NewTitle
) : DocumentHistoryEvent;

public sealed record DocumentItemRecorded(
    int ItemId,
    DocumentItemType Type,
    string Description
) : DocumentHistoryEvent;

public sealed record DocumentPublicationRecorded
    : DocumentHistoryEvent;