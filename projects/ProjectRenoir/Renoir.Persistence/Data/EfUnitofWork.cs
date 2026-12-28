namespace Renoir.Persistence.Data;

public sealed class EfUnitOfWork
{
    private readonly RenoirDbContext _context;

    public EfUnitOfWork(RenoirDbContext context)
    {
        _context = context;
    }

    public void Execute(Action operation)
    {
        ArgumentNullException.ThrowIfNull(operation);

        using var transaction =
            _context.Database.BeginTransaction();

        try
        {
            operation();

            transaction.Commit();
        }
        catch
        {
            try
            {
                transaction.Rollback();
            }
            finally
            {
                _context.ChangeTracker.Clear();
            }

            throw;
        }
    }
}