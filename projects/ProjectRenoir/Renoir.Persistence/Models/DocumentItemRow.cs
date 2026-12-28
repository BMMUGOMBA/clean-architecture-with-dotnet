using Renoir.Domain.Documents;

namespace Renoir.Persistence.Models;

public sealed class DocumentItemRow
{
    public int Id { get; set; }

    public int DocumentId { get; set; }

    public DocumentItemType Type { get; set; }

    public string Description { get; set; } =
        string.Empty;

    public int Position { get; set; }
}