using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;
using WatchNet.Shared.Validation;

namespace WatchNet.Models.Media;

public record MediaItemDto(
    [Required] [Range(1, int.MaxValue)] int TmdbId,
    [Required] [MaxLength(MediaItemConstraints.TitleMaxLength)] string Title,
    [Required] [EnumDataType(typeof(MediaType))] MediaType MediaType,
    [MaxLength(MediaItemConstraints.ImdbIdMaxLength)] string? ImdbId = null,
    [MaxLength(MediaItemConstraints.OriginalTitleMaxLength)] string? OriginalTitle = null,
    [MaxLength(MediaItemConstraints.ImagePathMaxLength)] string? PosterPath = null,
    [MaxLength(MediaItemConstraints.ImagePathMaxLength)] string? BackdropPath = null,
    DateOnly? ReleaseDate = null
)
{
    public static readonly Expression<Func<MediaItem, MediaItemDto>> Projection =
        m => new MediaItemDto(
            m.TmdbId,
            m.Title,
            m.MediaType,
            m.ImdbId,
            m.OriginalTitle,
            m.PosterPath,
            m.BackdropPath,
            m.ReleaseDate
        );

    public static MediaItemDto FromTmdb(ITmdbWatchableDto media, MediaType mediaType) =>
        new(
            media.TmdbId,
            media.Title ?? string.Empty,
            mediaType,
            string.IsNullOrWhiteSpace(media.ImdbId) ? null : media.ImdbId.Trim(),
            media.OriginalTitle,
            media.PosterPath,
            media.BackdropPath,
            media.ReleaseDate
        );

    public MediaItem ToEntity() =>
        new()
        {
            TmdbId = TmdbId,
            ImdbId = string.IsNullOrWhiteSpace(ImdbId) ? null : ImdbId.Trim(),
            Title = Title.Trim(),
            OriginalTitle = string.IsNullOrWhiteSpace(OriginalTitle)
                ? Title.Trim()
                : OriginalTitle.Trim(),
            PosterPath = PosterPath?.Trim() ?? string.Empty,
            BackdropPath = BackdropPath?.Trim() ?? string.Empty,
            ReleaseDate = ReleaseDate ?? default,
            MediaType = MediaType,
        };
}
