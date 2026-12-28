using Renoir.Domain.Documents;

namespace Renoir.Domain.EventSourcing;

public static class DocumentEventReplayer
{
    public static Document Replay(
        IEnumerable<DocumentHistoryEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);

        using var enumerator = events.GetEnumerator();

        if (!enumerator.MoveNext() ||
            enumerator.Current is not DocumentDraftRecorded created)
        {
            throw new InvalidOperationException(
                "The event stream must begin with document creation."
            );
        }

        var document = Document.CreateDraft(
            created.DocumentId,
            created.ProductId,
            new DocumentTitle(created.Title),
            created.Type,
            created.ReleaseDate
        );

        while (enumerator.MoveNext())
        {
            switch (enumerator.Current)
            {
                case DocumentTitleChanged renamed:

                    document.Rename(
                        new DocumentTitle(renamed.NewTitle)
                    );

                    break;

                case DocumentItemRecorded item:

                    document.AddItem(
                        item.ItemId,
                        item.Type,
                        item.Description
                    );

                    break;

                case DocumentPublicationRecorded:

                    document.Publish();

                    break;

                default:

                    throw new InvalidOperationException(
                        "Unsupported document history event."
                    );
            }
        }

        document.ClearDomainEvents();

        return document;
    }
}