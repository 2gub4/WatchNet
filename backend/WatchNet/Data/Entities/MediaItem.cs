using Microsoft.Extensions.Diagnostics.HealthChecks;
using WatchNet.Data.Enums;

namespace WatchNet.Data.Entities;

public class MediaItem
{
    public int Id { get; set; }

    public int TmdbId { get; set; }
    public string? ImdbId { get; set; }
    public string? Title { get; set; }
    public string? OriginalTitle { get; set; }
    public string? PosterPath { get; set; }
    public DateOnly ReleaseDate { get; set; }


    public MediaType MediaType { get; set; }

    public ICollection<ListItem> ListItems { get; set; } = [];
    public ICollection<Rating> Ratings { get; set; } = [];
}
