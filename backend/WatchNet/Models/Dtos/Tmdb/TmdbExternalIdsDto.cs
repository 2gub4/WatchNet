using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record ExternalIds
{
    [JsonPropertyName("imdb_id")]
    public string ImdbId { get; init; } = string.Empty;
}
