namespace Renoir.Persistence.Models;

public sealed class DocumentSummaryRow
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Title { get; set; } = string.Empty;

    public int Type { get; set; }

    public int Status { get; set; }

    public string ReleaseDate { get; set; } = string.Empty;

    public long ItemCount { get; set; }
}