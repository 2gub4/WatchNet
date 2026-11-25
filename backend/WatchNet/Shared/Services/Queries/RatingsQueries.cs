using Microsoft.EntityFrameworkCore;
using WatchNet.Data;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Media;
using WatchNet.Models.Ratings;

namespace WatchNet.Shared.Services.Queries;

public enum CreateRatingStatus
{
    Created,
    AlreadyRated,
    MediaNotFound,
}

public record CreateRatingResult(CreateRatingStatus Status, RatingDto? Rating = null);

public static class RatingsQueries
{
    public static Task<CreateRatingResult> CreateRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        MediaItemDto? mediaItemDto,
        CreateRatingDto ratingDto,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var mediaItem = await dbContext.MediaItems.FirstOrDefaultAsync(
                    m => m.TmdbId == tmdbId && m.MediaType == mediaType,
                    ct
                );

                if (mediaItem is not null)
                {
                    var alreadyRated = await dbContext
                        .Ratings.AsNoTracking()
                        .AnyAsync(
                            r => r.UserId == userId && r.MediaItemId == mediaItem.Id,
                            ct
                        );

                    if (alreadyRated)
                        return new CreateRatingResult(CreateRatingStatus.AlreadyRated);
                }
                else
                {
                    if (mediaItemDto is null)
                        return new CreateRatingResult(CreateRatingStatus.MediaNotFound);

                    mediaItem = mediaItemDto.ToEntity();
                }

                var newRating = new Rating
                {
                    UserId = userId,
                    MediaItem = mediaItem,
                    OverallScore = NormalizeScore(ratingDto.OverallScore),
                    Comment = NormalizeComment(ratingDto.Comment),
                    CreatedAt = DateTime.UtcNow,
                    Subscores = [.. (ratingDto.Subscores ?? [])
                        .Select(s => new RatingSubscore
                        {
                            Criterion = s.Criterion,
                            Value = s.Value,
                        })],
                };

                dbContext.Ratings.Add(newRating);
                await dbContext.SaveChangesAsync(ct);

                var dto = await GetRatingByIdAsync(dbContext, newRating.Id, ct);
                return new CreateRatingResult(CreateRatingStatus.Created, dto);
            },
            cancellationToken
        );

    public static Task<RatingDto?> UpdateRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        UpdateRatingDto ratingDto,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var existingRating = await FindUserRatingAsync(
                    dbContext,
                    userId,
                    tmdbId,
                    mediaType,
                    ct
                );

                if (existingRating is null)
                    return null;

                existingRating.OverallScore = NormalizeScore(ratingDto.OverallScore);
                existingRating.Comment = NormalizeComment(ratingDto.Comment);
                existingRating.UpdatedAt = DateTime.UtcNow;

                var requestedSubscores = (ratingDto.Subscores ?? []).ToDictionary(
                    s => s.Criterion,
                    s => s.Value
                );

                var removedSubscores = existingRating
                    .Subscores.Where(s => !requestedSubscores.ContainsKey(s.Criterion))
                    .ToList();

                dbContext.RatingSubscores.RemoveRange(removedSubscores);

                foreach (var subscore in existingRating.Subscores.Except(removedSubscores))
                    subscore.Value = requestedSubscores[subscore.Criterion];

                var existingCriteria = existingRating
                    .Subscores.Select(s => s.Criterion)
                    .ToHashSet();

                foreach (var (criterion, value) in requestedSubscores)
                {
                    if (existingCriteria.Contains(criterion))
                        continue;

                    existingRating.Subscores.Add(
                        new RatingSubscore { Criterion = criterion, Value = value }
                    );
                }

                await dbContext.SaveChangesAsync(ct);

                return await GetRatingByIdAsync(dbContext, existingRating.Id, ct);
            },
            cancellationToken
        );

    public static Task<bool> DeleteRatingAsync(
        this IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    ) =>
        dbContext.ExecuteInTransactionAsync(
            async ct =>
            {
                var existingRating = await FindUserRatingAsync(
                    dbContext,
                    userId,
                    tmdbId,
                    mediaType,
                    ct
                );

                if (existingRating is null)
                    return false;

                dbContext.RatingSubscores.RemoveRange(existingRating.Subscores);
                dbContext.Ratings.Remove(existingRating);

                await dbContext.SaveChangesAsync(ct);

                return true;
            },
            cancellationToken
        );

    private static Task<Rating?> FindUserRatingAsync(
        IWatchNetDbContext dbContext,
        string userId,
        int tmdbId,
        MediaType mediaType,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .Ratings.Include(r => r.Subscores)
            .FirstOrDefaultAsync(
                r =>
                    r.UserId == userId
                    && r.MediaItem.TmdbId == tmdbId
                    && r.MediaItem.MediaType == mediaType,
                cancellationToken
            );

    private static Task<RatingDto> GetRatingByIdAsync(
        IWatchNetDbContext dbContext,
        int ratingId,
        CancellationToken cancellationToken
    ) =>
        dbContext
            .Ratings.AsNoTracking()
            .Where(r => r.Id == ratingId)
            .Select(RatingDto.Projection)
            .FirstAsync(cancellationToken);

    private static decimal NormalizeScore(decimal score) =>
        Math.Round(score, 1, MidpointRounding.AwayFromZero);

    private static string? NormalizeComment(string? comment) =>
        string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
}

