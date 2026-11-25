using Microsoft.EntityFrameworkCore;
using WatchNet.Data;

namespace WatchNet.Shared.Services;

public static class DbExtensions
{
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

                await using var transaction = await dbContext.Database.BeginTransactionAsync(ct);

                var result = await op(ct);

                await transaction.CommitAsync(ct);

                return result;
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

