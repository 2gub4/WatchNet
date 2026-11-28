using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace WatchNet.Data;

public static class DbExtensions
{
    public static bool IsUniqueViolation(this DbUpdateException exception) =>
        exception.InnerException
            is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };

    public static Task<TResult> ExecuteInTransactionAsync<TResult>(
        this IWatchNetDbContext dbContext,
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default
    )
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        return strategy.ExecuteAsync(
            operation,
            async (op, ct) =>
            {
                dbContext.ChangeTracker.Clear();

                try
                {
                    await using var transaction = await dbContext.Database.BeginTransactionAsync(
                        ct
                    );

                    var result = await op(ct);

                    if (dbContext.Database.CurrentTransaction is not null)
                        await transaction.CommitAsync(ct);

                    return result;
                }
                catch
                {
                    dbContext.ChangeTracker.Clear();
                    throw;
                }
            },
            verifySucceeded: null,
            cancellationToken: cancellationToken
        );
    }

    public static Task ExecuteInTransactionAsync(
        this IWatchNetDbContext dbContext,
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default
    ) =>
        dbContext.ExecuteInTransactionAsync<object?>(
            async ct =>
            {
                await operation(ct);
                return null;
            },
            cancellationToken
        );
}
