using Microsoft.EntityFrameworkCore;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Ratings;

namespace WatchNet.Data.Queries;

public enum RatingSubscoreStatus
{
    Created,
    Updated,
    Deleted,
    RatingNotFound,
    NotFound,
    AlreadyExists,
}

public static class RatingSubscoresQueries
{
    public static Task<List<RatingSubscoreDto>> GetRatingSubscoresAsync(
        this IWatchNetDbContext dbContext,
        int ratingId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .RatingSubscores.AsNoTracking()
            .Where(s => s.RatingId == ratingId)
            .OrderBy(s => s.Criterion)
            .Select(RatingSubscoreDto.Projection)
            .ToListAsync(cancellationToken);

    public static Task<List<RatingSubscoreDto>> GetRatingSubscoresAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .RatingSubscores.AsNoTracking()
            .Where(s =>
                s.Rating.UserId == userId
                && s.Rating.MediaItem.TmdbId == tmdbId
                && s.Rating.MediaItem.MediaType == mediaType
            )
            .OrderBy(s => s.Criterion)
            .Select(RatingSubscoreDto.Projection)
            .ToListAsync(cancellationToken);

    public static async Task<RatingSubscoreStatus> CreateRatingSubscoresAsync(
        this IWatchNetDbContext dbContext,
        int ratingId,
        IEnumerable<RatingSubscoreDto> subscores,
        CancellationToken cancellationToken
    )
    {
        if (!await dbContext.RatingExistsByIdAsync(ratingId, cancellationToken))
            return RatingSubscoreStatus.RatingNotFound;

        var entities = subscores
            .DistinctBy(s => s.Criterion)
            .Select(s => s.ToEntity(ratingId))
            .ToList();

        if (entities.Count == 0)
            return RatingSubscoreStatus.Created;

        var criteria = entities.Select(e => e.Criterion).ToList();
        var anyExists = await dbContext
            .RatingSubscores.AsNoTracking()
            .AnyAsync(
                s => s.RatingId == ratingId && criteria.Contains(s.Criterion),
                cancellationToken
            );

        if (anyExists)
            return RatingSubscoreStatus.AlreadyExists;

        dbContext.RatingSubscores.AddRange(entities);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return RatingSubscoreStatus.Created;
        }
        catch (DbUpdateException ex) when (ex.IsUniqueViolation())
        {
            dbContext.ChangeTracker.Clear();
            return RatingSubscoreStatus.AlreadyExists;
        }
    }

    public static async Task<RatingSubscoreStatus> UpdateRatingSubscoresAsync(
        this IWatchNetDbContext dbContext,
        int ratingId,
        IEnumerable<RatingSubscoreDto>? subscores,
        CancellationToken cancellationToken
    )
    {
        var rating = await dbContext
            .Ratings.Include(r => r.Subscores)
            .FirstOrDefaultAsync(r => r.Id == ratingId, cancellationToken);

        if (rating is null)
            return RatingSubscoreStatus.RatingNotFound;

        SyncSubscores(rating, subscores);
        rating.UpdatedAt = DateTime.UtcNow;

        await dbContext.SaveChangesAsync(cancellationToken);

        return RatingSubscoreStatus.Updated;
    }

    public static async Task<RatingSubscoreStatus> DeleteRatingSubscoreAsync(
        this IWatchNetDbContext dbContext,
        int ratingId,
        RatingCriterion criterion,
        CancellationToken cancellationToken
    )
    {
        var deleted = await dbContext
            .RatingSubscores.Where(s => s.RatingId == ratingId && s.Criterion == criterion)
            .ExecuteDeleteAsync(cancellationToken);

        return deleted == 0 ? RatingSubscoreStatus.NotFound : RatingSubscoreStatus.Deleted;
    }

    public static void SyncSubscores(Rating rating, IEnumerable<RatingSubscoreDto>? subscores)
    {
        var requested = (subscores ?? [])
            .DistinctBy(s => s.Criterion)
            .ToDictionary(s => s.Criterion);

        foreach (var existing in rating.Subscores.ToList())
        {
            if (requested.Remove(existing.Criterion, out var updated))
            {
                existing.Value = updated.Value;
            }
            else
            {
                rating.Subscores.Remove(existing);
            }
        }

        foreach (var added in requested.Values)
        {
            rating.Subscores.Add(added.ToEntity());
        }
    }
}
