using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities;

public class MediaItem
{
    public int Id { get; set; }

    public int TmdbId { get; set; }
    public string? ImdbId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string OriginalTitle { get; set; } = string.Empty;
    public string PosterPath { get; set; } = string.Empty; /* = default image when no poster is available */
    public string BackdropPath { get; set; } = string.Empty; /* = default image when no poster is available */
    public DateOnly ReleaseDate { get; set; }
    public MediaType MediaType { get; set; }

    public ICollection<ListItem> ListItems { get; set; } = [];
    public ICollection<Rating> Ratings { get; set; } = [];
}
