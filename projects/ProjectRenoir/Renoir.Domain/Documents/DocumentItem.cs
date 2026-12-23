namespace Renoir.Domain.Documents;

public sealed class DocumentItem
{
    public int Id { get; }

    public DocumentItemType Type { get; }

    public string Description { get; }

    internal DocumentItem(
        int id,
        DocumentItemType type,
        string description)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id)
            );
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException(
                "Invalid document item type.",
                nameof(type)
            );
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException(
                "Document item description cannot be empty.",
                nameof(description)
            );
        }

        Id = id;
        Type = type;
        Description = description.Trim();
    }
}