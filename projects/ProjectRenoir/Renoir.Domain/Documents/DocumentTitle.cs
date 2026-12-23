namespace Renoir.Domain.Documents;

public sealed record DocumentTitle
{
    public string Value { get; }

    public DocumentTitle(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Document title cannot be empty.",
                nameof(value)
            );
        }

        Value = value.Trim();
    }

    public override string ToString()
    {
        return Value;
    }
}