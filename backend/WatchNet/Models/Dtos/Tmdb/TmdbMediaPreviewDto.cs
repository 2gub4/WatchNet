using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbMediaPreviewDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("title")]
    public string? Title { get; init; } = null;

    [JsonPropertyName("name")]
    public string? Name { get; init; } = null;

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; } = null;

    [JsonPropertyName("profile_path")]
    public string? ProfilePath { get; init; } = null;

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; } = null;

    [JsonPropertyName("media_type")]
    public string? MediaType { get; init; } = null;

    [JsonPropertyName("popularity")]
    public decimal Popularity { get; init; }

}
