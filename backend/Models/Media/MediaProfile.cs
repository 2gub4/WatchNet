using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Omdb;
using WatchNet.Models.Ratings;

namespace WatchNet.Models.Media;

public class MediaProfile<TMediaDetails>(TMediaDetails details)
{
    public TMediaDetails Details { get; init; } = details;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OmdbRatingsDto? OmdbRatings { get; init; } = default;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RatingDto? UserRating { get; init; } = default;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<RatingDto>? WatchNetRatings { get; init; } = default;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<int>? ContainingLists { get; init; } = default;

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? StreamingLink { get; set; }
}
