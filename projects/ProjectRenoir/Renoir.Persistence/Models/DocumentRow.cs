using Renoir.Domain.Documents;

namespace Renoir.Persistence.Models;

public sealed class DocumentRow
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Title { get; set; } = string.Empty;

    public DocumentType Type { get; set; }

    public DocumentStatus Status { get; set; }

    public DateOnly ReleaseDate { get; set; }

    public List<DocumentItemRow> Items { get; set; }
        = new();
}