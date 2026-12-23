using System.Text.Json.Serialization;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbMediaPreviewDto
{
    [JsonPropertyName("id")]
    public int TmdbId { get; init; }

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; } = null;

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; } = null;

    [JsonPropertyName("original_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalTitle { get; init; } = null;

    [JsonPropertyName("original_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalName { get; init; } = null;

    [JsonPropertyName("original_language")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalLanguage { get; init; } = null;

    [JsonPropertyName("known_for_department")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? KnownForDepartment { get; init; } = null;

    [JsonPropertyName("genre_ids")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<int>? GenreIds { get; init; } = null;

    [JsonPropertyName("poster_path")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? PosterPath { get; init; } = null;

    [JsonPropertyName("profile_path")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ProfilePath { get; init; } = null;

    [JsonPropertyName("backdrop_path")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? BackdropPath { get; init; } = null;

    [JsonPropertyName("media_type")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? MediaType { get; init; } = null;

    [JsonPropertyName("release_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ReleaseDate { get; init; } = null;

    [JsonPropertyName("first_air_date")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FirstAirDate { get; init; } = null;

    [JsonPropertyName("popularity")]
    public decimal Popularity { get; init; }

    [JsonPropertyName("vote_average")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public double? VoteAverage { get; init; } = null;

    [JsonPropertyName("vote_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? VoteCount { get; init; } = null;

    [JsonIgnore]
    public DateOnly? ParsedReleaseDate =>
        DateOnly.TryParse(
            ReleaseDate ?? FirstAirDate,
            System.Globalization.CultureInfo.InvariantCulture,
            out var date
        )
            ? date
            : null;
}
