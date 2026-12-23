using Renoir.Domain.Events;
namespace Renoir.Domain.Documents;

public sealed class Document : IEquatable<Document>
{
    public int Id { get; }

    public int ProductId { get; }

    public DocumentTitle Title { get; private set; }

    public DocumentType Type { get; }

    public DocumentStatus Status { get; private set; }

    public DateOnly ReleaseDate { get; private set; }

    private Document(
        int id,
        int productId,
        DocumentTitle title,
        DocumentType type,
        DateOnly releaseDate)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id)
            );
        }

        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(productId)
            );
        }

        ArgumentNullException.ThrowIfNull(title);

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException(
                "Invalid document type.",
                nameof(type)
            );
        }

        Id = id;
        ProductId = productId;
        Title = title;
        Type = type;
        ReleaseDate = releaseDate;

        Status = DocumentStatus.Draft;
    }

    public void Rename(DocumentTitle title)
    {
        ArgumentNullException.ThrowIfNull(title);

        EnsureDraft();

        Title = title;
    }

    public void Reschedule(DateOnly releaseDate)
    {
        EnsureDraft();

        ReleaseDate = releaseDate;
    }

    private void EnsureDraft()
    {
        if (Status != DocumentStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft documents can be modified."
            );
        }
    }

    private readonly List<DocumentItem> _items = new();

    public IReadOnlyList<DocumentItem> Items =>
        _items.AsReadOnly();

    public void AddItem(
    int itemId,
    DocumentItemType type,
        string description)
    {
        EnsureDraft();

        bool itemExists = _items.Any(
            item => item.Id == itemId
        );

        if (itemExists)
        {
            throw new InvalidOperationException(
                "A document item with this ID already exists."
            );
        }

        var item = new DocumentItem(
            itemId,
            type,
            description
        );

        _items.Add(item);
    }

    public bool RemoveItem(int itemId)
    {
        EnsureDraft();

        int removedCount = _items.RemoveAll(
            item => item.Id == itemId
        );

        return removedCount > 0;
    }
public void Publish()
{
    EnsureDraft();

    if (_items.Count == 0)
    {
        throw new InvalidOperationException(
            "A document must contain at least one item."
        );
    }

    Status = DocumentStatus.Published;

    _domainEvents.Add(
        new DocumentPublished(Id, ProductId)
    );
}
public void Archive()
{
    if (Status != DocumentStatus.Published)
    {
        throw new InvalidOperationException(
            "Only published documents can be archived."
        );
    }

    Status = DocumentStatus.Archived;

    _domainEvents.Add(
        new DocumentArchived(Id, ProductId)
    );
}

public void EditItem(
    int itemId,
    DocumentItemType type,
    string description)
{
    EnsureDraft();

    int index = _items.FindIndex(
        item => item.Id == itemId
    );

    if (index == -1)
    {
        throw new InvalidOperationException(
            "The requested document item does not exist."
        );
    }

    var updatedItem = new DocumentItem(
        itemId,
        type,
        description
    );

    _items[index] = updatedItem;
}
public bool Equals(Document? other)
{
    return other is not null &&
           Id == other.Id;
}

public override bool Equals(object? obj)
{
    return obj is Document other &&
           Equals(other);
}

public override int GetHashCode()
{
    return Id.GetHashCode();
}

public static bool operator ==(
    Document? left,
    Document? right)
{
    return object.Equals(left, right);
}

public static bool operator !=(
    Document? left,
    Document? right)
{
    return !(left == right);
}

public static Document CreateDraft(
    int id,
    int productId,
    DocumentTitle title,
    DocumentType type,
    DateOnly releaseDate)
{
    return new Document(
        id,
        productId,
        title,
        type,
        releaseDate
    );
}
public static Document CreateReleaseNote(
    int id,
    int productId,
    DocumentTitle title,
    DateOnly releaseDate)
{
    return CreateDraft(
        id,
        productId,
        title,
        DocumentType.ReleaseNote,
        releaseDate
    );
}
public static Document CreateRoadmap(
    int id,
    int productId,
    DocumentTitle title,
    DateOnly plannedReleaseDate)
{
    return CreateDraft(
        id,
        productId,
        title,
        DocumentType.Roadmap,
        plannedReleaseDate
    );
}

private readonly List<IDomainEvent> _domainEvents = new();
public IReadOnlyList<IDomainEvent> DomainEvents =>
    _domainEvents.AsReadOnly();

public void ClearDomainEvents()
{
    _domainEvents.Clear();
}
}