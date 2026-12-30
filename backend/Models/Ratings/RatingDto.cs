using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Models.Media;

namespace WatchNet.Models.Ratings;

public record RatingDto(
    int Id,
    string? UserName,
    decimal OverallScore,
    string? Comment,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    List<RatingSubscoreDto> Subscores,
    MediaItemDto? Media = null
)
{
    public static readonly Expression<Func<Rating, RatingDto>> Projection =
        r => new RatingDto(
            r.Id,
            r.User.UserName,
            r.OverallScore,
            r.Comment,
            r.CreatedAt,
            r.UpdatedAt,
            r.Subscores.AsQueryable().Select(RatingSubscoreDto.Projection).ToList(),
            null
        );

    public static readonly Expression<Func<Rating, RatingDto>> WithMediaProjection =
        r => new RatingDto(
            r.Id,
            r.User.UserName,
            r.OverallScore,
            r.Comment,
            r.CreatedAt,
            r.UpdatedAt,
            r.Subscores.AsQueryable().Select(RatingSubscoreDto.Projection).ToList(),
            new MediaItemDto(
                r.MediaItem.TmdbId,
                r.MediaItem.Title,
                r.MediaItem.MediaType,
                r.MediaItem.ImdbId,
                r.MediaItem.OriginalTitle,
                r.MediaItem.PosterPath,
                r.MediaItem.BackdropPath,
                r.MediaItem.ReleaseDate
            )
        );
}
