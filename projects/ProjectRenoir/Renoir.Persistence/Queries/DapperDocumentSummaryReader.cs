using System.Data;
using Dapper;
using Renoir.Persistence.Models;

namespace Renoir.Persistence.Queries;

public sealed class DapperDocumentSummaryReader
{
    private readonly IDbConnection _connection;

    public DapperDocumentSummaryReader(
        IDbConnection connection)
    {
        ArgumentNullException.ThrowIfNull(connection);

        _connection = connection;
    }

    public IReadOnlyList<DocumentSummaryRow> GetByProductId(
        int productId,
        int maxResults)
    {
        if (productId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(productId)
            );
        }

        if (maxResults <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(maxResults)
            );
        }

        const string sql = """
            SELECT
                d.Id,
                d.ProductId,
                d.Title,
                d.Type,
                d.Status,
                d.ReleaseDate,
                COUNT(i.Id) AS ItemCount
            FROM Documents d
            LEFT JOIN DocumentItems i
                ON d.Id = i.DocumentId
            WHERE d.ProductId = @ProductId
            GROUP BY
                d.Id,
                d.ProductId,
                d.Title,
                d.Type,
                d.Status,
                d.ReleaseDate
            ORDER BY d.Id
            LIMIT @MaxResults;
            """;

        return _connection
            .Query<DocumentSummaryRow>(
                sql,
                new
                {
                    ProductId = productId,
                    MaxResults = maxResults
                }
            )
            .ToList()
            .AsReadOnly();
    }
}