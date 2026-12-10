using System.Text.Json.Serialization;
using WatchNet.Models.Dtos.Tmdb.Converters;

namespace WatchNet.Models.Dtos.Tmdb;

public record TmdbPersonCombinedCreditsDto
{
    public const int MaxCreditItems = 25;

    private List<TmdbPersonCastCreditDto> _cast = [];
    private List<TmdbPersonCrewCreditDto> _crew = [];

    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public int Id { get; init; }

    [JsonPropertyName("cast")]
    public List<TmdbPersonCastCreditDto> Cast
    {
        get => _cast;
        init =>
            _cast = [
                .. (value ?? [])
                    .OrderBy(c => IsSelfAppearance(c.Character))
                    .ThenByDescending(c => c.Popularity)
                    .ThenByDescending(c => c.ReleaseDate ?? c.FirstAirDate)
                    .Take(MaxCreditItems),
            ];
    }

    [JsonPropertyName("crew")]
    public List<TmdbPersonCrewCreditDto> Crew
    {
        get => _crew;
        init =>
            _crew = [
                .. (value ?? [])
                    .OrderByDescending(c => c.Popularity)
                    .ThenByDescending(c => c.ReleaseDate ?? c.FirstAirDate)
                    .Take(MaxCreditItems),
            ];
    }

    private static bool IsSelfAppearance(string? character) =>
        !string.IsNullOrWhiteSpace(character)
        && (
            character.Contains("Self", StringComparison.OrdinalIgnoreCase)
            || character.Contains("Himself", StringComparison.OrdinalIgnoreCase)
            || character.Contains("Herself", StringComparison.OrdinalIgnoreCase)
        );
}

public record TmdbPersonCastCreditDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("order")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? Order { get; init; }

    [JsonPropertyName("media_type")]
    public string MediaType { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    [JsonPropertyName("original_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalTitle { get; init; }

    [JsonPropertyName("original_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalName { get; init; }

    [JsonPropertyName("character")]
    public string? Character { get; init; }

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("release_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? ReleaseDate { get; init; }

    [JsonPropertyName("first_air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? FirstAirDate { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EpisodeCount { get; init; }
}

public record TmdbPersonCrewCreditDto
{
    [JsonPropertyName("id")]
    public int Id { get; init; }

    [JsonPropertyName("credit_id")]
    public string CreditId { get; init; } = string.Empty;

    [JsonPropertyName("media_type")]
    public string MediaType { get; init; } = string.Empty;

    [JsonPropertyName("title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Title { get; init; }

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; init; }

    [JsonPropertyName("original_title")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalTitle { get; init; }

    [JsonPropertyName("original_name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? OriginalName { get; init; }

    [JsonPropertyName("department")]
    public string Department { get; init; } = string.Empty;

    [JsonPropertyName("job")]
    public string Job { get; init; } = string.Empty;

    [JsonPropertyName("poster_path")]
    public string? PosterPath { get; init; }

    [JsonPropertyName("backdrop_path")]
    public string? BackdropPath { get; init; }

    [JsonPropertyName("release_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? ReleaseDate { get; init; }

    [JsonPropertyName("first_air_date")]
    [JsonConverter(typeof(NullableDateOnlyJsonConverter))]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateOnly? FirstAirDate { get; init; }

    [JsonPropertyName("popularity")]
    public double Popularity { get; init; }

    [JsonPropertyName("episode_count")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? EpisodeCount { get; init; }
}
