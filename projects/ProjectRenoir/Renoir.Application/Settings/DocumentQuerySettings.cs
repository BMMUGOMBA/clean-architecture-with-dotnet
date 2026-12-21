namespace Renoir.Application.Settings;

public sealed class DocumentQuerySettings
{
    public const string SectionName = "Documents";

    public int MaxSummaryResults { get; set; } = 100;
}