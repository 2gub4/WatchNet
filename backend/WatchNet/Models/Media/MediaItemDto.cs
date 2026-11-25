using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using WatchNet.Data.Entities;
using WatchNet.Data.Enums;
using WatchNet.Models.Dtos;

namespace WatchNet.Models.Media;

public record MediaItemDto(
    [Range(1, int.MaxValue)] int TmdbId,
    string? ImdbId,
    [Required] string Title,
    string? OriginalTitle,
    string? PosterPath,
    string? BackdropPath,
    DateOnly? ReleaseDate,
    [EnumDataType(typeof(MediaType))] MediaType MediaType
)
{
    public static readonly Expression<Func<MediaItem, MediaItemDto>> Projection = m =>
        new MediaItemDto(
            m.TmdbId,
            m.ImdbId,
            m.Title ?? string.Empty,
            m.OriginalTitle,
            m.PosterPath,
            m.BackdropPath,
            m.ReleaseDate,
            m.MediaType
        );

    public static MediaItemDto FromTmdb(ITmdbWatchableDto media, MediaType mediaType) =>
        new(
            media.TmdbId,
            string.IsNullOrWhiteSpace(media.ImdbId) ? null : media.ImdbId,
            media.Title ?? string.Empty,
            media.OriginalTitle,
            media.PosterPath,
            media.BackdropPath,
            media.ReleaseDate,
            mediaType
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
            PosterPath = PosterPath ?? string.Empty,
            BackdropPath = BackdropPath ?? string.Empty,
            ReleaseDate = ReleaseDate ?? default,
            MediaType = MediaType,
        };
}

