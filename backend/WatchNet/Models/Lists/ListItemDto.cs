using WatchNet.Data.Enums;

namespace WatchNet.Models.Lists;

public record ListItemDto(
    int Id,
    int MediaItemId,
    int TmdbId,
    string? Title,
    string? PosterPath,
    MediaType MediaType,
    DateTime AddedAt
);
