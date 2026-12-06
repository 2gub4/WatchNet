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
        CancellationToken ct = default
    )
    {
        var strategy = dbContext.Database.CreateExecutionStrategy();

        return strategy.ExecuteAsync(
            operation,
            async (op, innerCt) =>
            {
                dbContext.ChangeTracker.Clear();

                try
                {
                    await using var transaction = await dbContext.Database.BeginTransactionAsync(
                        innerCt
                    );

                    var result = await op(innerCt);

                    if (dbContext.Database.CurrentTransaction is not null)
                        await transaction.CommitAsync(innerCt);

                    return result;
                }
                catch
                {
                    dbContext.ChangeTracker.Clear();
                    throw;
                }
            },
            verifySucceeded: null,
            cancellationToken: ct
        );
    }

    public static Task ExecuteInTransactionAsync(
        this IWatchNetDbContext dbContext,
        Func<CancellationToken, Task> operation,
        CancellationToken ct = default
    ) =>
        dbContext.ExecuteInTransactionAsync<object?>(
            async innerCt =>
            {
                await operation(innerCt);
                return null;
            },
            ct
        );
}
